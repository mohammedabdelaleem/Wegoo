using Mapster;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Wegoo.Application.Interfaces;
using Wegoo.Utilities.Extensions;
using Wegoo.Web.ViewModels.Admin;



namespace Wegoo.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]
public class HomeController(
	IAdminDashboardService dashboardService) : Controller
{
    private readonly IAdminDashboardService _dashboardService = dashboardService;

	public async Task<IActionResult> Index(CancellationToken cancellationToken=default)
	{
        var dto = await _dashboardService
            .GetDashboardAsync(cancellationToken);

        return View(dto.Adapt<HomeAdminVM>());
    }

	public IActionResult Error()
	{
		return View();
	}

}
