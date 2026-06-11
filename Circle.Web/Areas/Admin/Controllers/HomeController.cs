using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Wegoo.Application.Interfaces;
using Wegoo.Utilities.Extensions;
using Wegoo.Web.ViewModels.Admin;



namespace Wegoo.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]
public class HomeController(
	IUnitOfWork unitOfWork,
	UserManager<ApplicationUser> userManager) : Controller
{

	private readonly IUnitOfWork _unitOfWork = unitOfWork;
	private readonly UserManager<ApplicationUser> _userManager = userManager;


	public async Task<IActionResult> Index(CancellationToken cancellationToken=default)
	{
		//var user = User;////testing : why sometimes get image and sometimes no ??

		var homeVM = new HomeAdminVM();
		homeVM.UsersCount = await _userManager.Users.CountAsync(cancellationToken);
		homeVM.PostsCount = await _unitOfWork.Post.CountAsync(cancellationToken: cancellationToken);
		homeVM.ReportsCount = await _unitOfWork.Report.CountAsync(distinctByExpression:x=> new {x.UserId, x.PostId} ,cancellationToken: cancellationToken);
		return View(homeVM);
	}


	//public async Task<IActionResult> FillHomeVM()

	public IActionResult Error()
	{
		return View();
	}

}
