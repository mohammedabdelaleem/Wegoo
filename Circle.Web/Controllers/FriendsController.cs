using Microsoft.AspNetCore.Mvc;

namespace Wegoo.Web.Controllers;

public class FriendsController(UserManager<ApplicationUser> userManager) : BaseController(userManager)
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public IActionResult Index()
    {
        return View();
    }
}
