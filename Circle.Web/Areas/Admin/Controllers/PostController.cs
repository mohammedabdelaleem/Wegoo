using Microsoft.AspNetCore.Authorization;

namespace Wegoo.Web.Areas.Admin.Controllers
{
  [Area(nameof(DefaultRoles.Admin))]
  [Authorize(Roles = nameof(DefaultRoles.Admin))]
    public class PostController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
