namespace Wegoo.Web.ViewModels.Admin;

public class ReportDetailsVM
{
    public int PostId { get; set; }

    public string PostOwnerName { get; set; }

    public string? Content { get; set; }

    public string? ImgName { get; set; }

    public int ReportsCount { get; set; }

    public List<ReporterVM> Reporters { get; set; } = [];
}