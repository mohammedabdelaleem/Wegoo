using Microsoft.AspNetCore.SignalR;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.DTOs;
using Wegoo.Infrastructure.Persistance;
using Wegoo.Infrastructure.Hubs;
using static Wegoo.Utilities.Abstractions.Consts.SharedData;

namespace Wegoo.Infrastructure.Services;

public class NotificationService(
    AppDbContext context,
    IHubContext<NotificationsHub> hubContext,
    IFriendshipService friendshipService


    ) : INotificationService
{
    private readonly AppDbContext _context = context;
    private readonly IHubContext<NotificationsHub> _hubContext = hubContext;
    private readonly IFriendshipService _friendshipService = friendshipService;

    // get all user notifications
    public async Task<List<NotificationDto>> GetAllAsync(string userId, CancellationToken cancellationToken = default)
    {
        var notifications = await _context.Notifications
            .Where(n => n.RecieverId == userId)
            .OrderBy(x=>x.IsRead)
            .ThenByDescending(x=>x.CreatedBy)
            .Select(n => new NotificationDto
            {
                Id = n.Id, 
                Message = n.Message,
                Type = n.Type,
                RecieverId = userId,
                SenderFullName = n.SenderFullName,
                SenderImageName = n.SenderImageName,
                PostId = n.PostId,
                CreateAt = n.CreatedDate,
                IsRead = n.IsRead 
            }).ToListAsync(cancellationToken);

        return notifications;
    }

    public async Task SendNotificationAsync(NotificationDto notificationDto, CancellationToken cancellationToken = default)
    {
        // store notificatoan
        var newNotification = new Notification
        {
            Message = notificationDto.Message,
            RecieverId = notificationDto.RecieverId,
            SenderFullName = notificationDto.SenderFullName,
            SenderImageName = notificationDto.SenderImageName,
            Type = notificationDto.Type,
            CreatedDate = notificationDto.CreateAt,
            UpdatedDate = notificationDto.CreateAt,
            PostId = notificationDto.PostId
        };

        await _context.Notifications.AddAsync(newNotification, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        notificationDto.UnReadNotificationCount = await GetUnReadNotificationCountAsync(notificationDto.RecieverId, cancellationToken);

        // trigger notification on event
        await _hubContext.Clients.User(notificationDto.RecieverId)
              .SendAsync("newNotification", notificationDto, cancellationToken: cancellationToken);

    }

    public async Task SendNotificationIntoFriendsAsync(string userId, NotificationDto notificationDto, CancellationToken cancellationToken = default)
    {

        //var allFriendships = await _friendshipService.GetAllFriendshipsAsync(cancellationToken);
        //var friendsIds = _friendshipService.GetFriendsOfUser(userId, allFriendships);

        var friendsIds = await _friendshipService.GetFriendsIds(userId, cancellationToken);

        var notifications = friendsIds.Select(friendId => new Notification
        {
            Message = notificationDto.Message,
            RecieverId = friendId,
            SenderFullName = notificationDto.SenderFullName,
            SenderImageName = notificationDto.SenderImageName,
            Type = notificationDto.Type,
            CreatedDate = notificationDto.CreateAt,
            UpdatedDate = notificationDto.CreateAt,
            PostId = notificationDto.PostId
        }).ToList();

        await _context.Notifications.AddRangeAsync(notifications, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);


        var unreadCounts = await _context.Notifications
           .Where(x => friendsIds.Contains(x.RecieverId) && !x.IsRead)
           .GroupBy(x => x.RecieverId)
           .Select(x => new
           {
               UserId = x.Key,
               Count = x.Count()
           }).ToDictionaryAsync(
               x => x.UserId,
               x => x.Count,
               cancellationToken);


        var tasks = friendsIds.Select(friendId =>
        {
            var dto = new NotificationDto
            {
                Message = notificationDto.Message,
                SenderFullName = notificationDto.SenderFullName,
                SenderImageName = notificationDto.SenderImageName,
                Type = notificationDto.Type,
                PostId = notificationDto.PostId,
                RecieverId = friendId,
                CreateAt = notificationDto.CreateAt,
                UnReadNotificationCount = unreadCounts.GetValueOrDefault(friendId)
            };

            return _hubContext.Clients.User(friendId)
                .SendAsync("newNotification", dto, cancellationToken);
        });

        await Task.WhenAll(tasks); // much faster

    }

    public async Task<int> GetUnReadNotificationCountAsync(string userId, CancellationToken cancellationToken = default)
    {
        var unreadNotificationCount = await _context.Notifications.CountAsync(x => x.RecieverId == userId && !x.IsRead, cancellationToken: cancellationToken);
        return unreadNotificationCount;
    }

    public string GenerateMessage(string notificationType)
    {
        return notificationType switch
        {
            NotificationTypes.NewPost => "Added New Post",
            NotificationTypes.Like => "Liked Your Post",
            NotificationTypes.Favourite => "Favourite Your Post",
            NotificationTypes.AddComment => "Added New Comment On Your Post",
            NotificationTypes.FriendRequest => "Sent Friend Request",
            NotificationTypes.FriendShipRejection => "Rejected Your Friendship",
            NotificationTypes.FriendShipApproval => "Accepted Your Friendship",
            _ => string.Empty
        };

    }

    // toggle notification status
    public async Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default)
    {
        var notificationDb = await _context.Notifications
             .Where(x => x.Id == id && !x.IsRead).SingleOrDefaultAsync();

        if (notificationDb is not null)
        {
            notificationDb.IsRead = !notificationDb.IsRead;

            await _context.SaveChangesAsync(cancellationToken);
        }

        return;
    }

    //delete notification 
    public async Task Remove(int id, CancellationToken cancellationToken = default)
    {
        var notificationDb = await _context.Notifications
             .Where(x => x.Id == id && !x.IsRead).SingleOrDefaultAsync(cancellationToken);

        if (notificationDb is not null)
        {
            _context.Remove(notificationDb);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

 
 
}
