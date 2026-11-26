using Microsoft.Extensions.Caching.Memory;

namespace Wegoo.Infrastructure.Services;

/// <summary>
/// Runtime-editable settings (stored in the SiteSettings table, cached in memory).
/// Inject this anywhere in the app to read an admin-managed value.
/// </summary>
public interface ISettingsService
{
    Task<string> GetAsync(string key, string defaultValue, CancellationToken cancellationToken = default);
    Task<int> GetIntAsync(string key, int defaultValue, CancellationToken cancellationToken = default);
    Task<bool> GetBoolAsync(string key, bool defaultValue, CancellationToken cancellationToken = default);

    /// <summary>All stored values (keys that were never saved are not included).</summary>
    Task<Dictionary<string, string?>> GetAllAsync(CancellationToken cancellationToken = default);

    Task SetAsync(string key, string? value, string? updatedBy, CancellationToken cancellationToken = default);
}

public class SettingsService(AppDbContext context, IMemoryCache cache) : ISettingsService
{
    private const string CacheKey = "site-settings";

    private readonly AppDbContext _context = context;
    private readonly IMemoryCache _cache = cache;

    public async Task<Dictionary<string, string?>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CacheKey, out Dictionary<string, string?>? cached) && cached is not null)
            return cached;

        var all = await _context.SiteSettings
            .AsNoTracking()
            .ToDictionaryAsync(s => s.Key, s => s.Value, cancellationToken);

        _cache.Set(CacheKey, all, TimeSpan.FromMinutes(5));
        return all;
    }

    public async Task<string> GetAsync(string key, string defaultValue, CancellationToken cancellationToken = default)
    {
        var all = await GetAllAsync(cancellationToken);

        return all.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value)
            ? value
            : defaultValue;
    }

    public async Task<int> GetIntAsync(string key, int defaultValue, CancellationToken cancellationToken = default)
    {
        var raw = await GetAsync(key, string.Empty, cancellationToken);
        return int.TryParse(raw, out var parsed) ? parsed : defaultValue;
    }

    public async Task<bool> GetBoolAsync(string key, bool defaultValue, CancellationToken cancellationToken = default)
    {
        var raw = await GetAsync(key, string.Empty, cancellationToken);
        return bool.TryParse(raw, out var parsed) ? parsed : defaultValue;
    }

    public async Task SetAsync(string key, string? value, string? updatedBy, CancellationToken cancellationToken = default)
    {
        var setting = await _context.SiteSettings
            .FirstOrDefaultAsync(s => s.Key == key, cancellationToken);

        if (setting is null)
        {
            setting = new SiteSetting { Key = key };
            _context.SiteSettings.Add(setting);
        }

        setting.Value = value;
        setting.UpdatedAt = DateTime.UtcNow;
        setting.UpdatedBy = updatedBy;

        await _context.SaveChangesAsync(cancellationToken);

        _cache.Remove(CacheKey);
    }
}
