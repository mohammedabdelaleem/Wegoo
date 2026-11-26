using Wegoo.Domain.DTOs;
using Wegoo.Domain.DTOs.Admin;

namespace Wegoo.Web.Areas.Admin.ViewComponents;

// =====================================================================
//  Dashboard widgets. A widget is an ordinary view component. To add one:
//    1. write the component here (or in any file of this project),
//    2. add its view at Areas/Admin/Views/Shared/Components/<Name>/Default.cshtml,
//    3. list it in the Widgets of a module (see DashboardModule).
// =====================================================================

public class AdminOverviewStatsViewComponent(IAdminAnalyticsService analytics) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
        => View(await analytics.GetOverviewAsync(HttpContext.RequestAborted));
}

public class GrowthChartVm
{
    public List<string> Labels { get; set; } = [];
    public List<GrowthSeries> Series { get; set; } = [];
}

public record GrowthSeries(string Name, List<int> Data);

public class AdminGrowthChartViewComponent(IAdminAnalyticsService analytics) : ViewComponent
{
    private const int Days = 30;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var ct = HttpContext.RequestAborted;
        var vm = new GrowthChartVm();

        // one query after another (a DbContext cannot be used by two queries at the same time)
        var users = await analytics.GetDailySeriesAsync(AnalyticsMetric.Users, Days, ct);
        var posts = await analytics.GetDailySeriesAsync(AnalyticsMetric.Posts, Days, ct);
        var comments = await analytics.GetDailySeriesAsync(AnalyticsMetric.Comments, Days, ct);
        var likes = await analytics.GetDailySeriesAsync(AnalyticsMetric.Likes, Days, ct);

        vm.Labels = users.Select(p => p.Date.ToString("MMM d")).ToList();
        vm.Series =
        [
            new("New users", users.Select(p => p.Count).ToList()),
            new("Posts", posts.Select(p => p.Count).ToList()),
            new("Comments", comments.Select(p => p.Count).ToList()),
            new("Likes", likes.Select(p => p.Count).ToList())
        ];

        return View(vm);
    }
}

public class AdminTopHashtagsViewComponent(IAdminDashboardService dashboard) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
        => View(await dashboard.GetTopHashtagsAsync(8, HttpContext.RequestAborted));
}

public class AdminRecentUsersViewComponent(IAdminDashboardService dashboard) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
        => View(await dashboard.GetRecentUsersAsync(6, HttpContext.RequestAborted));
}

public class AdminRecentActivityViewComponent(IAuditService audit) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
        => View(await audit.GetRecentAsync(8, HttpContext.RequestAborted));
}
