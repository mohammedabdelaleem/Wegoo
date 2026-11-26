using Wegoo.Domain.DTOs.Admin;
using Wegoo.Utilities.Extensions;
using Wegoo.Web.Areas.Admin.Infrastructure;
using Wegoo.Web.Areas.Admin.Models;

namespace Wegoo.Web.Areas.Admin.Controllers;

[HasPermission(Perm.UsersView)]
public class UsersController(
    IAdminUserService userService,
    IAdminPermissionService permissionService,
    RoleManager<ApplicationRole> roleManager) : AdminControllerBase
{
    private readonly IAdminUserService _userService = userService;
    private readonly IAdminPermissionService _permissionService = permissionService;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

    public async Task<IActionResult> Index(
        [FromQuery] UserFilter filter, int page = 1, CancellationToken cancellationToken = default)
    {
        var vm = new UsersIndexVm
        {
            Filter = filter,
            Result = await _userService.GetPagedAsync(filter, page, await GetPageSizeAsync(cancellationToken), cancellationToken),
            Roles = await _roleManager.Roles
                .Where(r => !r.IsDeleted)
                .OrderBy(r => r.Name)
                .Select(r => r.Name!)
                .ToListAsync(cancellationToken)
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(string id, CancellationToken cancellationToken)
    {
        var user = await _userService.GetDetailsAsync(id, cancellationToken);
        if (user is null)
            return NotFound();

        var isSelf = user.Id == User.GetUserId();
        var targetIsAdmin = user.Roles.Contains(DefaultRoles.Admin);
        var actorIsAdmin = User.IsInRole(DefaultRoles.Admin);

        // a non-admin can look at an administrator's profile, but not act on it
        var canActOnTarget = !isSelf && (actorIsAdmin || !targetIsAdmin);

        var vm = new UserDetailsVm
        {
            User = user,
            IsSelf = isSelf,
            IsAdminAccount = targetIsAdmin,
            AssignableRoles = await _userService.GetAssignableRolesAsync(User, cancellationToken),
            CanBan = canActOnTarget && await _permissionService.HasPermissionAsync(User, Perm.UsersBan, cancellationToken),
            CanChangeRoles = canActOnTarget && await _permissionService.HasPermissionAsync(User, Perm.UsersRoles, cancellationToken),
            CanDelete = canActOnTarget && !targetIsAdmin && await _permissionService.HasPermissionAsync(User, Perm.UsersDelete, cancellationToken)
        };

        return View(vm);
    }

    [HttpPost, HasPermission(Perm.UsersBan)]
    public async Task<IActionResult> Ban(string id, string duration, string? reason, CancellationToken cancellationToken)
    {
        DateTimeOffset? until = duration switch
        {
            "1d" => DateTimeOffset.UtcNow.AddDays(1),
            "7d" => DateTimeOffset.UtcNow.AddDays(7),
            "30d" => DateTimeOffset.UtcNow.AddDays(30),
            "perm" => null,
            _ => DateTimeOffset.UtcNow.AddDays(1)
        };

        Notify(await _userService.BanAsync(User, id, until, reason, cancellationToken));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, HasPermission(Perm.UsersBan)]
    public async Task<IActionResult> Unban(string id, CancellationToken cancellationToken)
    {
        Notify(await _userService.UnbanAsync(User, id, cancellationToken));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, HasPermission(Perm.UsersBan)]
    public async Task<IActionResult> ConfirmEmail(string id, CancellationToken cancellationToken)
    {
        Notify(await _userService.ConfirmEmailAsync(User, id, cancellationToken));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, HasPermission(Perm.UsersRoles)]
    public async Task<IActionResult> SetRoles(string id, string[]? roles, CancellationToken cancellationToken)
    {
        Notify(await _userService.SetRolesAsync(User, id, roles ?? [], cancellationToken));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, HasPermission(Perm.UsersDelete)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        var result = await _userService.DeleteAsync(User, id, cancellationToken);
        Notify(result);

        return result.Success
            ? RedirectToAction(nameof(Index))
            : RedirectToAction(nameof(Details), new { id });
    }
}
