using Wegoo.Domain.DTOs;
using Wegoo.Infrastructure.Persistance;

namespace Wegoo.Web.Services;

public class NotificationService(AppDbContext context) : INotificationService
{
    private readonly AppDbContext _context = context;


    public async Task AddNotification(NewNotificationDto notificationDto, CancellationToken cancellationToken=default)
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
    }

    public async Task<int> GetUnReadNotificationCountAsync(string userId, CancellationToken cancellationToken = default)
    {
        var unreadNotificationCount = await _context.Notifications.CountAsync(x =>x.RecieverId == userId && !x.IsRead, cancellationToken: cancellationToken);
        return unreadNotificationCount;
    }
}
