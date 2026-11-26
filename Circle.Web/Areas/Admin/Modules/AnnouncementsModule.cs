using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class AnnouncementsModule : IAdminModule
{
    public string Key => "announcements";
    public string Title => "Announcements";
    public string Icon => "bi-megaphone";
    public string Section => "Engagement";
    public int Order => 90;
    public string Controller => "Announcements";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.AnnouncementsSend, "Send announcements to users")
    ];
}
