using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class PostsModule : IAdminModule
{
    public string Key => "posts";
    public string Title => "Posts";
    public string Icon => "bi-card-text";
    public string Section => "Content";
    public int Order => 40;
    public string Controller => "Posts";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.PostsView, "View posts"),
        new(Perm.PostsModerate, "Delete, restore and change the privacy of posts")
    ];
}
