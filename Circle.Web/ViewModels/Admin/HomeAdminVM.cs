namespace Wegoo.Web.ViewModels.Admin;

public class HomeAdminVM
{
    public DashboardStatisticsVM Statistics { get; set; } = new();

    public List<ReportedPostVM> RecentReports { get; set; } = [];

    public List<UserSummaryVM> RecentUsers { get; set; } = [];

    public List<TopHashtagVM> TopHashtags { get; set; } = [];
}