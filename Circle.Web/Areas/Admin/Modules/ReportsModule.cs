using Wegoo.Infrastructure.Persistance;
using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class ReportsModule : IAdminModule
{
    public string Key => "reports";
    public string Title => "Reports";
    public string Icon => "bi-flag";
    public string Section => "Content";
    public int Order => 50;
    public string Controller => "Reports";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.ReportsView, "View reported posts"),
        new(Perm.ReportsResolve, "Dismiss reports and act on reported posts")
    ];

    // red bubble in the menu: how many posts have open reports
    public async Task<int?> GetBadgeAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var context = services.GetRequiredService<AppDbContext>();

        var count = await context.Reports
            .Where(r => !r.IsDeleted)
            .Select(r => r.PostId)
            .Distinct()
            .CountAsync(cancellationToken);

        return count > 0 ? count : null;
    }
}
