using System.Security.Claims;
using Wegoo.Infrastructure.Services;

namespace Wegoo.Web.Areas.Admin.Infrastructure;

/// <summary>Knows every registered admin module and answers "what may this user see?".</summary>
public interface IAdminModuleRegistry
{
    IReadOnlyList<IAdminModule> Modules { get; }

    /// <summary>All permission keys of all modules (used to validate the role editor).</summary>
    IReadOnlySet<string> KnownPermissionKeys { get; }

    Task<List<AdminMenuSection>> GetMenuAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);

    Task<List<AdminWidget>> GetWidgetsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
}

public class AdminModuleRegistry(
    IEnumerable<IAdminModule> modules,
    IAdminPermissionService permissionService,
    IServiceProvider serviceProvider) : IAdminModuleRegistry
{
    private readonly IAdminPermissionService _permissionService = permissionService;
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public IReadOnlyList<IAdminModule> Modules { get; } = modules
        .OrderBy(m => m.Order)
        .ThenBy(m => m.Title)
        .ToList();

    public IReadOnlySet<string> KnownPermissionKeys { get; } = modules
        .SelectMany(m => m.Permissions)
        .Select(p => p.Key)
        .ToHashSet(StringComparer.OrdinalIgnoreCase);

    public async Task<List<AdminMenuSection>> GetMenuAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        var allowed = await GetAllowedAsync(user, cancellationToken);
        var sections = new List<AdminMenuSection>();

        foreach (var module in Modules)
        {
            if (module.Permissions.Count == 0 || !allowed(module.Permissions[0].Key))
                continue;

            int? badge = null;
            try
            {
                badge = await module.GetBadgeAsync(_serviceProvider, cancellationToken);
            }
            catch (Exception)
            {
                // a broken badge must never take the whole menu down
            }

            var section = sections.FirstOrDefault(s => s.Title == module.Section);
            if (section is null)
            {
                section = new AdminMenuSection(module.Section, []);
                sections.Add(section);
            }

            section.Entries.Add(new AdminMenuEntry(
                module.Key, module.Title, module.Icon, module.Controller, module.Order, badge));
        }

        return sections;
    }

    public async Task<List<AdminWidget>> GetWidgetsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        var allowed = await GetAllowedAsync(user, cancellationToken);

        return Modules
            .SelectMany(m => m.Widgets)
            .Where(w => w.Permission is null || allowed(w.Permission))
            .OrderBy(w => w.Order)
            .ToList();
    }

    private async Task<Func<string, bool>> GetAllowedAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        if (user.IsInRole(DefaultRoles.Admin))
            return _ => true;

        var permissions = await _permissionService.GetPermissionsAsync(user, cancellationToken);
        return key => permissions.Contains(key);
    }
}
