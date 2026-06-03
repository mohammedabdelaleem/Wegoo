using Wegoo.Domain.DTOs;

namespace Wegoo.Web.Services;

public interface INotificationService
{
    Task AddNotification(NewNotificationDto notificationDto, CancellationToken cancellationToken = default);
    Task<int> GetUnReadNotificationCountAsync(string userId, CancellationToken cancellationToken = default);
}
