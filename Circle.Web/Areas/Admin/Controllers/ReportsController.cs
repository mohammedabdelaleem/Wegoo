using Wegoo.Domain.DTOs.Admin;
using Wegoo.Web.Areas.Admin.Infrastructure;
using Wegoo.Web.Areas.Admin.Models;

namespace Wegoo.Web.Areas.Admin.Controllers;

[HasPermission(Perm.ReportsView)]
public class ReportsController(
    IAdminContentService contentService,
    IAdminPermissionService permissionService) : AdminControllerBase
{
    private readonly IAdminContentService _contentService = contentService;
    private readonly IAdminPermissionService _permissionService = permissionService;

    /// <summary>The moderation queue: posts that have open reports, most reported first.</summary>
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var filter = new PostFilter { Status = "reported" };

        return View(new PostsIndexVm
        {
            Filter = filter,
            Result = await _contentService.GetPostsAsync(filter, page, await GetPageSizeAsync(cancellationToken), cancellationToken)
        });
    }

    public async Task<IActionResult> Review(int id, CancellationToken cancellationToken)
    {
        var details = await _contentService.GetPostAsync(id, cancellationToken);
        if (details is null)
            return NotFound();

        ViewBag.CanResolve = await _permissionService.HasPermissionAsync(User, Perm.ReportsResolve, cancellationToken);
        return View(details);
    }

    [HttpPost, HasPermission(Perm.ReportsResolve)]
    public async Task<IActionResult> Dismiss(int id, CancellationToken cancellationToken)
    {
        Notify(await _contentService.DismissReportsAsync(id, cancellationToken));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, HasPermission(Perm.ReportsResolve)]
    public async Task<IActionResult> DeletePost(int id, CancellationToken cancellationToken)
    {
        Notify(await _contentService.SetPostDeletedAsync(id, true, cancellationToken));
        return RedirectToAction(nameof(Index));
    }
}
