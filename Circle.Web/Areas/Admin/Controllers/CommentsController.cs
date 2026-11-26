using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Controllers;

[HasPermission(Perm.CommentsView)]
public class CommentsController(IAdminContentService contentService) : AdminControllerBase
{
    private readonly IAdminContentService _contentService = contentService;

    public async Task<IActionResult> Index(string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewBag.Search = search;
        return View(await _contentService.GetCommentsAsync(search, page, await GetPageSizeAsync(cancellationToken), cancellationToken));
    }

    [HttpPost, HasPermission(Perm.CommentsDelete)]
    public async Task<IActionResult> Delete(int id, string? returnUrl, CancellationToken cancellationToken)
    {
        Notify(await _contentService.DeleteCommentAsync(id, cancellationToken));
        return RedirectBack(returnUrl, nameof(Index));
    }
}
