using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class StoriesModule : IAdminModule
{
    public string Key => "stories";
    public string Title => "Stories";
    public string Icon => "bi-lightning-charge";
    public string Section => "Content";
    public int Order => 70;
    public string Controller => "Stories";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.StoriesView, "View stories"),
        new(Perm.StoriesDelete, "Delete stories")
    ];
}
