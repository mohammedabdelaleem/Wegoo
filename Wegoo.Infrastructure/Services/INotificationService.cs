using Wegoo.Domain.DTOs;

namespace Wegoo.Infrastructure.Services;

public interface INotificationService
{
    Task SendNotificationAsync(NotificationDto userDto, CancellationToken cancellationToken = default);
    //Task AddNotification(NewNotificationDto notificationDto,string targetPostUserId, CancellationToken cancellationToken = default);
    Task<int> GetUnReadNotificationCountAsync(string userId, CancellationToken cancellationToken = default);
    string GenerateMessage(string notificationType);
}
