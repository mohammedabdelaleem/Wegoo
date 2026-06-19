namespace Wegoo.Web.ViewModels.Admin;

public class ReportsDashboardVM
{
    public int ReportedPostsCount { get; set; }

    public int TotalReportsCount { get; set; }

    public int HighestReportsCount { get; set; }

    public List<ReportedPostVM> ReportedPosts { get; set; } = [];
}
