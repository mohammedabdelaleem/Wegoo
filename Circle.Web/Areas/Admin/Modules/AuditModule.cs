using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class AuditModule : IAdminModule
{
    public string Key => "audit";
    public string Title => "Audit log";
    public string Icon => "bi-clock-history";
    public string Section => "System";
    public int Order => 100;
    public string Controller => "Audit";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.AuditView, "View the audit log")
    ];
}
