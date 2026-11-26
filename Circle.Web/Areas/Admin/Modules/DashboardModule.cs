using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class DashboardModule : IAdminModule
{
    public string Key => "dashboard";
    public string Title => "Dashboard";
    public string Icon => "bi-speedometer2";
    public string Section => "Overview";
    public int Order => 10;
    public string Controller => "Home";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.DashboardView, "View the dashboard")
    ];

    public IReadOnlyList<AdminWidget> Widgets =>
    [
        new("AdminOverviewStats", Columns: 12, Order: 10),
        new("AdminGrowthChart", Columns: 8, Order: 20),
        new("AdminTopHashtags", Columns: 4, Order: 30),
        new("AdminRecentUsers", Columns: 6, Order: 40),
        new("AdminRecentActivity", Columns: 6, Order: 50, Permission: Perm.AuditView)
    ];
}
