using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using Wegoo.Application.Interfaces;
using Wegoo.Utilities.Extensions;

namespace Wegoo.Web.Controllers;

[Authorize]
public class FavouriteController(
                    IUnitOfWork unitOfWork,
                    UserManager<ApplicationUser> userManager) : BaseController(userManager)
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
		var userId = User.GetUserId()!;
        var favouritePostsForUser = 
            await _unitOfWork.Post.GetAllUserPostFavouritesAsync(userId, cancellationToken);
        return View(favouritePostsForUser);
    }
}
