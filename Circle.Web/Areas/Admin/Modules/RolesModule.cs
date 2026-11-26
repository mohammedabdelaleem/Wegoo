using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class RolesModule : IAdminModule
{
    public string Key => "roles";
    public string Title => "Roles & permissions";
    public string Icon => "bi-shield-lock";
    public string Section => "Community";
    public int Order => 30;
    public string Controller => "Roles";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.RolesView, "View roles"),
        new(Perm.RolesManage, "Create and delete roles, edit their permissions")
    ];
}
