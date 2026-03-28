
using System.Threading.Tasks;
using Wegoo.Application.Interfaces;

namespace Circle.Web.Controllers
{
    public class HomeController(IUnitOfWork unitOfWork) : Controller
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<IActionResult> Index()
        {

      var posts = await _unitOfWork.Post.GetAllAsync(include:q=>q.Include(x=>x.User));
     
            return View(posts);
        }

    public IActionResult NotFound() => View("~/Views/Shared/NotFound.cshtml");
  }
}
