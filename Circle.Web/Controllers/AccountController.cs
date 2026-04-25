using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Wegoo.Utilities.Extensions;

namespace Wegoo.Web.Controllers;

[Authorize]
public class AccountController(UserManager<ApplicationUser> userManager) : BaseController(userManager)
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId()!;
        var user= (await _userManager.FindByIdAsync(userId));

        var updatedUserProfileVm = user.Adapt<UpdateProfileVM>();


        return View(updatedUserProfileVm);
    }
}
