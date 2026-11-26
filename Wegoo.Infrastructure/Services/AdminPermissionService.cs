using System.Security.Claims;
using Microsoft.Extensions.Caching.Memory;

namespace Wegoo.Infrastructure.Services;

/// <summary>
/// Answers "what may this signed-in user do in the admin panel?".
/// Permissions are stored as role claims (AspNetRoleClaims, type "permission").
/// The built-in Admin role always has every permission.
/// </summary>
public interface IAdminPermissionService
{
    Task<HashSet<string>> GetPermissionsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<bool> HasPermissionAsync(ClaimsPrincipal user, string permission, CancellationToken cancellationToken = default);

    /// <summary>True for Admins, and for users whose roles grant at least one permission.</summary>
    Task<bool> HasAdminAccessAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);

    /// <summary>Call after a role's permissions or name change so the change applies immediately.</summary>
    void InvalidateRole(string roleName);
}

public class AdminPermissionService(
    RoleManager<ApplicationRole> roleManager,
    IMemoryCache cache) : IAdminPermissionService
{
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
    private readonly IMemoryCache _cache = cache;

    private static string CacheKey(string roleName) => $"admin-role-permissions:{roleName.ToUpperInvariant()}";

    public async Task<HashSet<string>> GetPermissionsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (user.Identity?.IsAuthenticated != true)
            return result;

        var roleNames = user.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .Distinct()
            .ToList();

        foreach (var roleName in roleNames)
        {
            var permissions = await GetRolePermissionsAsync(roleName, cancellationToken);
            result.UnionWith(permissions);
        }

        return result;
    }

    public async Task<bool> HasPermissionAsync(ClaimsPrincipal user, string permission, CancellationToken cancellationToken = default)
    {
        if (user.Identity?.IsAuthenticated != true)
            return false;

        if (user.IsInRole(DefaultRoles.Admin))
            return true;

        var permissions = await GetPermissionsAsync(user, cancellationToken);
        return permissions.Contains(permission);
    }

    public async Task<bool> HasAdminAccessAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        if (user.Identity?.IsAuthenticated != true)
            return false;

        if (user.IsInRole(DefaultRoles.Admin))
            return true;

        var permissions = await GetPermissionsAsync(user, cancellationToken);
        return permissions.Count > 0;
    }

    public void InvalidateRole(string roleName)
    {
        if (!string.IsNullOrWhiteSpace(roleName))
            _cache.Remove(CacheKey(roleName));
    }

    private async Task<string[]> GetRolePermissionsAsync(string roleName, CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(CacheKey(roleName), out string[]? cached) && cached is not null)
            return cached;

        var role = await _roleManager.Roles
            .FirstOrDefaultAsync(r => r.Name == roleName && !r.IsDeleted, cancellationToken);

        string[] permissions = [];

        if (role is not null)
        {
            var claims = await _roleManager.GetClaimsAsync(role);

            permissions = claims
                .Where(c => c.Type == AdminClaimTypes.Permission)
                .Select(c => c.Value)
                .Distinct()
                .ToArray();
        }

        // short cache: permission changes apply quickly even if InvalidateRole is not called (e.g. several servers)
        _cache.Set(CacheKey(roleName), permissions, TimeSpan.FromMinutes(2));

        return permissions;
    }
}
