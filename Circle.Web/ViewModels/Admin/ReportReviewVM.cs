namespace Wegoo.Web.ViewModels.Admin;

public class ReportReviewVM
{
    public int PostId { get; set; }

    public string? Content { get; set; }

    public string? ImgName { get; set; }

    public string PostOwnerName { get; set; }

    public int ReportsCount { get; set; }

    public List<ReportItemVM> Reports { get; set; } = [];
    public List<ReasonSummaryVM> ReasonsSummary { get; set; } = [];
}