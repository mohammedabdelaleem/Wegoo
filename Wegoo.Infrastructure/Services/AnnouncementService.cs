using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using Wegoo.Domain.DTOs;
using Wegoo.Domain.DTOs.Admin;
using Wegoo.Infrastructure.Hubs;
using Wegoo.Utilities.Extensions;

namespace Wegoo.Infrastructure.Services;

/// <summary>Sends a notification from the admins to every user (or to every member of one role).</summary>
public interface IAnnouncementService
{
    public const int MaxLength = 300;

    Task<ServiceResult> BroadcastAsync(
        ClaimsPrincipal actor,
        string message,
        string? roleName,
        CancellationToken cancellationToken = default);
}

public class AnnouncementService(
    AppDbContext context,
    IHubContext<NotificationsHub> hubContext,
    IAuditService audit) : IAnnouncementService
{
    public const string NotificationType = "Announcement";
    private const int BatchSize = 500;

    private readonly AppDbContext _context = context;
    private readonly IHubContext<NotificationsHub> _hubContext = hubContext;
    private readonly IAuditService _audit = audit;

    public async Task<ServiceResult> BroadcastAsync(
        ClaimsPrincipal actor,
        string message,
        string? roleName,
        CancellationToken cancellationToken = default)
    {
        message = (message ?? string.Empty).Trim();

        if (message.Length < 3)
            return ServiceResult.Fail("Write a message of at least 3 characters.");

        if (message.Length > IAnnouncementService.MaxLength)
            return ServiceResult.Fail($"The message cannot be longer than {IAnnouncementService.MaxLength} characters.");

        // notifications are rendered as HTML on the client, so markup is not allowed
        if (message.Contains('<') || message.Contains('>'))
            return ServiceResult.Fail("HTML is not allowed in announcements.");

        var senderId = actor.GetUserId() ?? "system";
        var nowOffset = DateTimeOffset.UtcNow;

        var users = _context.Users
            .AsNoTracking()
            .Where(u => u.Id != senderId && (u.LockoutEnd == null || u.LockoutEnd <= nowOffset));

        if (!string.IsNullOrWhiteSpace(roleName))
        {
            var roleId = await _context.Roles
                .Where(r => r.Name == roleName)
                .Select(r => r.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (roleId is null)
                return ServiceResult.Fail("That role does not exist.");

            users = users.Where(u => _context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == roleId));
        }

        var recipientIds = await users.Select(u => u.Id).ToListAsync(cancellationToken);

        if (recipientIds.Count == 0)
            return ServiceResult.Fail("There is nobody to send this to.");

        var senderName = "Wegoo Team";
        var senderImage = actor.GetUserImageName();
        var createdAt = DateTime.UtcNow;

        foreach (var batch in recipientIds.Chunk(BatchSize))
        {
            var rows = batch.Select(id => new Notification
            {
                Type = NotificationType,
                Message = message,
                RecieverId = id,
                SenderId = senderId,
                SenderFullName = senderName,
                SenderImageName = senderImage,
                CreatedBy = Truncate(actor.GetUserFullname(), 80) ?? "admin",
                CreatedDate = createdAt,
                UpdatedDate = createdAt
            }).ToList();

            _context.Notifications.AddRange(rows);
            await _context.SaveChangesAsync(cancellationToken); // ids are generated here

            var batchIds = batch.ToList();

            var unread = await _context.Notifications
                .AsNoTracking()
                .Where(n => batchIds.Contains(n.RecieverId) && !n.IsRead)
                .GroupBy(n => n.RecieverId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.UserId, x => x.Count, cancellationToken);

            var pushes = rows.Select(row => _hubContext.Clients.User(row.RecieverId).SendAsync(
                "newNotification",
                new NotificationDto
                {
                    Id = row.Id,
                    Type = row.Type,
                    Message = row.Message,
                    RecieverId = row.RecieverId,
                    SenderId = row.SenderId,
                    SenderFullName = row.SenderFullName,
                    SenderImageName = row.SenderImageName,
                    CreateAt = row.CreatedDate,
                    UnReadNotificationCount = unread.TryGetValue(row.RecieverId, out var c) ? c : 1
                },
                cancellationToken));

            try
            {
                await Task.WhenAll(pushes);
            }
            catch (Exception)
            {
                // users who are offline (or a dropped connection) must not fail the broadcast:
                // the notification is already stored and appears the next time they open the site
            }

            _context.ChangeTracker.Clear(); // do not keep thousands of tracked rows
        }

        var audience = string.IsNullOrWhiteSpace(roleName) ? "all users" : $"role \"{roleName}\"";

        await _audit.LogAsync("Announcements", "Broadcast", "Announcement", null,
            $"To {audience} ({recipientIds.Count}): {message}", cancellationToken);

        return ServiceResult.Ok($"Announcement sent to {recipientIds.Count} user(s).");
    }

    private static string? Truncate(string? value, int max) =>
        string.IsNullOrEmpty(value) || value.Length <= max ? value : value[..max];
}
