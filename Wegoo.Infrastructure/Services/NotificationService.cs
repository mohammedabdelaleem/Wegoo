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
    IUnitOfWork unitOfWork


    ) : INotificationService
{
    private readonly AppDbContext _context = context;
    private readonly IHubContext<NotificationsHub> _hubContext = hubContext;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;


    public async Task SendNotificationAsync(NotificationDto notificationDto, CancellationToken cancellationToken=default)
    {
        // store notificatoan
        var newNotification = new Notification
        {
            Message = notificationDto.Message,
            RecieverId = notificationDto.RecivedUserId,
            SenderFullName = notificationDto.SenderFullName,
            SenderImageName = notificationDto.SenderImageName,
            Type = notificationDto.Type,
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = DateTime.UtcNow,
        };

        await _context.Notifications.AddAsync(newNotification, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        notificationDto.UnReadNotificationCount = await GetUnReadNotificationCountAsync(notificationDto.RecivedUserId, cancellationToken);

        // trigger notification on event
        await _hubContext.Clients.User(notificationDto.RecivedUserId)
              .SendAsync("newNotification", notificationDto, cancellationToken: cancellationToken);

    }
   
    public async Task<int> GetUnReadNotificationCountAsync(string userId, CancellationToken cancellationToken = default)
    {
        var unreadNotificationCount = await _context.Notifications.CountAsync(x =>x.RecieverId == userId && !x.IsRead, cancellationToken: cancellationToken);
        return unreadNotificationCount;
    }

    public string GenerateMessage(string notificationType)
    {
        return notificationType switch
        {
            NotificationTypes.NewPost => "Added New Post",
            NotificationTypes.Like => "Liked Your Post",
            NotificationTypes.Favourite => "Favourited Your Post",
            NotificationTypes.AddComment => "Added New Comment",
            NotificationTypes.FriendRequest => "Sent Friend Request",
            NotificationTypes.FriendShipRejection => "Rejected Your Friendship",
            NotificationTypes.FriendShipApproval => "Accepted Your Friendship",
            _ => string.Empty
        };

    }

    // get unread notificatoins
    // get all user notifications
    //delete notification 
    // update notification status into read



}
