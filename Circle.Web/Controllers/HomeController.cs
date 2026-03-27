
namespace Circle.Web.Controllers
{
    public class HomeController : Controller
    {
   
        public IActionResult Index()
        {
            return View();
        }

    public IActionResult NotFound() => View("~/Views/Shared/NotFound.cshtml");
  }
}
