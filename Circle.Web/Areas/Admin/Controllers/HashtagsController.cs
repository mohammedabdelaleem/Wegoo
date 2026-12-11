using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Controllers;

[HasPermission(Perm.HashtagsView)]
public class HashtagsController(IAdminContentService contentService) : AdminControllerBase
{
    private readonly IAdminContentService _contentService = contentService;

    public async Task<IActionResult> Index(string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewBag.Search = search;
        return View(await _contentService.GetHashtagsAsync(search, page, await GetPageSizeAsync(cancellationToken), cancellationToken));
    }

    [HttpPost, HasPermission(Perm.HashtagsDelete)]
    public async Task<IActionResult> Delete(int id, string? returnUrl, CancellationToken cancellationToken)
    {
        Notify(await _contentService.DeleteHashtagAsync(id, cancellationToken));
        return RedirectBack(returnUrl, nameof(Index));
    }
}
