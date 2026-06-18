namespace Wegoo.Web.ViewModels.Admin;

public class ReportedPostVM
{
    public int PostId { get; set; }

    public string PostOwnerName { get; set; }

    public string? Content { get; set; }
    public string? ImgName { get; set; }

    public int ReportsCount { get; set; }

    public DateTime LastReportedAt { get; set; }
}