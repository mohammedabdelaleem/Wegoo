using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class UsersModule : IAdminModule
{
    public string Key => "users";
    public string Title => "Users";
    public string Icon => "bi-people";
    public string Section => "Community";
    public int Order => 20;
    public string Controller => "Users";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.UsersView, "View users"),
        new(Perm.UsersBan, "Ban, unban and confirm emails"),
        new(Perm.UsersRoles, "Change a user's roles"),
        new(Perm.UsersDelete, "Delete users permanently")
    ];
}
