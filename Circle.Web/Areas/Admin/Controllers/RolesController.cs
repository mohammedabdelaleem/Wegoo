using Wegoo.Web.Areas.Admin.Infrastructure;
using Wegoo.Web.Areas.Admin.Models;

namespace Wegoo.Web.Areas.Admin.Controllers;

[HasPermission(Perm.RolesView)]
public class RolesController(
    IAdminRoleService roleService,
    IAdminModuleRegistry registry,
    IAdminPermissionService permissionService) : AdminControllerBase
{
    private readonly IAdminRoleService _roleService = roleService;
    private readonly IAdminModuleRegistry _registry = registry;
    private readonly IAdminPermissionService _permissionService = permissionService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(new RolesIndexVm
        {
            Roles = await _roleService.GetRolesAsync(cancellationToken),
            CanManage = await _permissionService.HasPermissionAsync(User, Perm.RolesManage, cancellationToken)
        });
    }

    [HttpPost, HasPermission(Perm.RolesManage)]
    public async Task<IActionResult> Create(string name, CancellationToken cancellationToken)
    {
        Notify(await _roleService.CreateAsync(User, name, cancellationToken));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, HasPermission(Perm.RolesManage)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        Notify(await _roleService.DeleteAsync(User, id, cancellationToken));
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Permissions(string id, CancellationToken cancellationToken)
    {
        var role = await _roleService.GetRoleAsync(id, cancellationToken);
        if (role is null)
            return NotFound();

        string? locked = null;

        if (role.Name == DefaultRoles.Admin)
            locked = "The Admin role always has every permission.";
        else if (role.IsDefault || role.Name == DefaultRoles.Member)
            locked = "The Member role is given to every user, so it cannot receive admin permissions.";
        else if (!User.IsInRole(DefaultRoles.Admin) && User.IsInRole(role.Name!))
            locked = "You cannot change the permissions of a role you belong to.";

        var canManage = await _permissionService.HasPermissionAsync(User, Perm.RolesManage, cancellationToken);

        return View(new RolePermissionsVm
        {
            Role = role,
            Modules = _registry.Modules,
            Granted = await _roleService.GetPermissionsAsync(id, cancellationToken),
            LockedReason = locked,
            CanManage = canManage
        });
    }

    [HttpPost, HasPermission(Perm.RolesManage)]
    public async Task<IActionResult> Permissions(string id, string[]? permissions, CancellationToken cancellationToken)
    {
        var result = await _roleService.SetPermissionsAsync(
            User, id, permissions ?? [], _registry.KnownPermissionKeys, cancellationToken);

        Notify(result);
        return RedirectToAction(nameof(Permissions), new { id });
    }
}
