using Microsoft.AspNetCore.SignalR;
using Wegoo.Application.Interfaces;
using Wegoo.Domain.DTOs;
using Wegoo.Infrastructure.Persistance;
using Wegoo.Infrastructure.Hubs;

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


    public async Task SendNotificationAsync(UserNotificationDto userDto,int postId, CancellationToken cancellationToken=default)
    {
        var currentpost = await _unitOfWork.Post.GetAsync(x => x.Id == postId && !x.IsDeleted, cancellationToken: cancellationToken);

        var notificationDto = new NewNotificationDto
        {
            Message = $"{userDto.FullName} Likes Your Post: {currentpost.Content}",
            RecieverId = currentpost.UserId,
            SenderName = userDto.FullName,
            SenderImageName = userDto.ImageName,
            Type = SharedData.NotificationTypes.Like,
        };

       
        await AddNotification(notificationDto, currentpost.UserId, cancellationToken);

    }
    public async Task AddNotification(NewNotificationDto notificationDto,string targetPostUserId, CancellationToken cancellationToken=default)
    {

      
        var newNotification = new Notification 
        {
            Message = notificationDto.Message,
            RecieverId = notificationDto.RecieverId,
            SenderName=notificationDto.SenderName,
            SenderImageName = notificationDto.SenderImageName,
            Type = notificationDto.Type,
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = DateTime.UtcNow,
        };

        await _context.Notifications.AddAsync(newNotification, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        

        notificationDto.UnReadNotificationCounter = await GetUnReadNotificationCountAsync(targetPostUserId, cancellationToken);

        // trigger notification on event
        await _hubContext.Clients.User(targetPostUserId)
              .SendAsync("newNotification", notificationDto, cancellationToken: cancellationToken);

    }

    public async Task<int> GetUnReadNotificationCountAsync(string userId, CancellationToken cancellationToken = default)
    {
        var unreadNotificationCount = await _context.Notifications.CountAsync(x =>x.RecieverId == userId && !x.IsRead, cancellationToken: cancellationToken);
        return unreadNotificationCount;
    }

    // get unread notificatoins
    // get all user notifications
    //delete notification 
    // update notification status into read


     
}
