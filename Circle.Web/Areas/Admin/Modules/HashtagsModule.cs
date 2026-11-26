using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class HashtagsModule : IAdminModule
{
    public string Key => "hashtags";
    public string Title => "Hashtags";
    public string Icon => "bi-hash";
    public string Section => "Content";
    public int Order => 80;
    public string Controller => "Hashtags";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.HashtagsView, "View hashtags"),
        new(Perm.HashtagsDelete, "Remove hashtags")
    ];
}
