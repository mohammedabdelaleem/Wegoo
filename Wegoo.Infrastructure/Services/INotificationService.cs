using Wegoo.Domain.DTOs;

namespace Wegoo.Infrastructure.Services;

public interface INotificationService
{
    Task SendNotificationAsync(UserNotificationDto userDto, int postId, CancellationToken cancellationToken = default);
    Task AddNotification(NewNotificationDto notificationDto,string targetPostUserId, CancellationToken cancellationToken = default);
    Task<int> GetUnReadNotificationCountAsync(string userId, CancellationToken cancellationToken = default);
}
