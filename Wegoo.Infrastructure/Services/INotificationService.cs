using Microsoft.AspNetCore.SignalR;
using Wegoo.Domain.DTOs;

namespace Wegoo.Infrastructure.Services;

public interface INotificationService
{
    Task SendNotificationAsync(NotificationDto notificationDto, CancellationToken cancellationToken = default);


    Task SendNotificationIntoFriendsAsync(string userId, NotificationDto notificationDto, CancellationToken cancellationToken = default);
   
    Task<int> GetUnReadNotificationCountAsync(string userId, CancellationToken cancellationToken = default);
    string GenerateMessage(string notificationType);

    Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default);
    Task Remove(int id, CancellationToken cancellationToken = default);

    Task<List<NotificationDto>> GetAllAsync(string userId, CancellationToken cancellationToken = default);


}
