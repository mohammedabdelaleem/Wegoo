using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class CommentsModule : IAdminModule
{
    public string Key => "comments";
    public string Title => "Comments";
    public string Icon => "bi-chat-left-text";
    public string Section => "Content";
    public int Order => 60;
    public string Controller => "Comments";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.CommentsView, "View comments"),
        new(Perm.CommentsDelete, "Delete comments")
    ];
}
