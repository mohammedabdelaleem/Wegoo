using Wegoo.Domain.DTOs.Admin;
using Wegoo.Web.Areas.Admin.Infrastructure;
using Wegoo.Web.Areas.Admin.Models;

namespace Wegoo.Web.Areas.Admin.Controllers;

[HasPermission(Perm.PostsView)]
public class PostsController(IAdminContentService contentService) : AdminControllerBase
{
    private readonly IAdminContentService _contentService = contentService;

    public async Task<IActionResult> Index(
        [FromQuery] PostFilter filter, int page = 1, CancellationToken cancellationToken = default)
    {
        return View(new PostsIndexVm
        {
            Filter = filter,
            Result = await _contentService.GetPostsAsync(filter, page, await GetPageSizeAsync(cancellationToken), cancellationToken)
        });
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var details = await _contentService.GetPostAsync(id, cancellationToken);
        return details is null ? NotFound() : View(details);
    }

    [HttpPost, HasPermission(Perm.PostsModerate)]
    public async Task<IActionResult> Delete(int id, string? returnUrl, CancellationToken cancellationToken)
    {
        Notify(await _contentService.SetPostDeletedAsync(id, true, cancellationToken));
        return RedirectBack(returnUrl, nameof(Details), new { id });
    }

    [HttpPost, HasPermission(Perm.PostsModerate)]
    public async Task<IActionResult> Restore(int id, string? returnUrl, CancellationToken cancellationToken)
    {
        Notify(await _contentService.SetPostDeletedAsync(id, false, cancellationToken));
        return RedirectBack(returnUrl, nameof(Details), new { id });
    }

    [HttpPost, HasPermission(Perm.PostsModerate)]
    public async Task<IActionResult> SetPrivate(int id, bool isPrivate, string? returnUrl, CancellationToken cancellationToken)
    {
        Notify(await _contentService.SetPostPrivateAsync(id, isPrivate, cancellationToken));
        return RedirectBack(returnUrl, nameof(Details), new { id });
    }
}
