using Microsoft.AspNetCore.Http;
using Wegoo.Domain.DTOs.Admin;
using Wegoo.Utilities.Extensions;

namespace Wegoo.Infrastructure.Services;

public interface IAuditService
{
    /// <summary>Records an admin action. The actor and IP address are taken from the current request.</summary>
    Task LogAsync(
        string module,
        string action,
        string? entityType = null,
        string? entityId = null,
        string? details = null,
        CancellationToken cancellationToken = default);

    Task<PagedResult<AuditLog>> GetPagedAsync(
        AuditFilter filter,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<List<string>> GetModulesAsync(CancellationToken cancellationToken = default);

    Task<List<AuditLog>> GetRecentAsync(int take, CancellationToken cancellationToken = default);
}

public class AuditService(AppDbContext context, IHttpContextAccessor httpContextAccessor) : IAuditService
{
    private readonly AppDbContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public async Task LogAsync(
        string module,
        string action,
        string? entityType = null,
        string? entityId = null,
        string? details = null,
        CancellationToken cancellationToken = default)
    {
        var http = _httpContextAccessor.HttpContext;
        var user = http?.User;

        var entry = new AuditLog
        {
            CreatedAt = DateTime.UtcNow,
            ActorId = Truncate(user?.GetUserId(), 255) ?? "system",
            ActorName = Truncate(user?.GetUserFullname(), 300) ?? "System",
            Module = Truncate(module, 80)!,
            Action = Truncate(action, 80)!,
            EntityType = Truncate(entityType, 80),
            EntityId = Truncate(entityId, 255),
            Details = Truncate(details, 1000),
            IpAddress = Truncate(http?.Connection.RemoteIpAddress?.ToString(), 64)
        };

        _context.AuditLogs.Add(entry);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<AuditLog>> GetPagedAsync(
        AuditFilter filter,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.AuditLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Module))
            query = query.Where(x => x.Module == filter.Module);

        if (!string.IsNullOrWhiteSpace(filter.Actor))
        {
            var actor = filter.Actor.Trim();
            query = query.Where(x => x.ActorName.Contains(actor));
        }

        if (filter.From.HasValue)
        {
            var from = filter.From.Value.Date;
            query = query.Where(x => x.CreatedAt >= from);
        }

        if (filter.To.HasValue)
        {
            var toExclusive = filter.To.Value.Date.AddDays(1);
            query = query.Where(x => x.CreatedAt < toExclusive);
        }

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .ToPagedAsync(page, pageSize, cancellationToken);
    }

    public async Task<List<string>> GetModulesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Select(x => x.Module)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AuditLog>> GetRecentAsync(int take, CancellationToken cancellationToken = default)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    private static string? Truncate(string? value, int max)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        return value.Length <= max ? value : value[..max];
    }
}
