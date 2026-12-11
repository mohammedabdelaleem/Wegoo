using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Controllers;

public class HomeController(
    IAdminModuleRegistry registry,
    IAdminPermissionService permissionService) : AdminControllerBase
{
    private readonly IAdminModuleRegistry _registry = registry;
    private readonly IAdminPermissionService _permissionService = permissionService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        // staff without the dashboard permission land on the first page they are allowed to use
        if (!await _permissionService.HasPermissionAsync(User, Perm.DashboardView, cancellationToken))
        {
            var menu = await _registry.GetMenuAsync(User, cancellationToken);
            var first = menu.SelectMany(s => s.Entries).FirstOrDefault();

            return first is null
                ? Forbid()
                : RedirectToAction("Index", first.Controller);
        }

        var widgets = await _registry.GetWidgetsAsync(User, cancellationToken);
        return View(widgets);
    }
}
