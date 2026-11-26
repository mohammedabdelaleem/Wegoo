using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Controllers;

[HasPermission(Perm.StoriesView)]
public class StoriesController(IAdminContentService contentService) : AdminControllerBase
{
    private readonly IAdminContentService _contentService = contentService;

    public async Task<IActionResult> Index(bool includeExpired = false, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewBag.IncludeExpired = includeExpired;
        return View(await _contentService.GetStoriesAsync(includeExpired, page, await GetPageSizeAsync(cancellationToken), cancellationToken));
    }

    [HttpPost, HasPermission(Perm.StoriesDelete)]
    public async Task<IActionResult> Delete(int id, string? returnUrl, CancellationToken cancellationToken)
    {
        Notify(await _contentService.DeleteStoryAsync(id, cancellationToken));
        return RedirectBack(returnUrl, nameof(Index));
    }
}
