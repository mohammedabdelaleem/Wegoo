using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using Wegoo.Application.Interfaces;
using Wegoo.Utilities.Extensions;

namespace Wegoo.Web.Controllers;

[Authorize]
public class FavouriteController(
                    IPostService postService,
                    UserManager<ApplicationUser> userManager) : BaseController(userManager)
{
    private readonly IPostService _postService = postService;
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
		var userId = User.GetUserId()!;
        var favouritePostsForUser = 
            await _postService.GetAllUserPostFavouritesAsync(userId, cancellationToken);
        return View(favouritePostsForUser);
    }
}
