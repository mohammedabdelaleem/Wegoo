namespace Wegoo.Web.Areas.Admin.Infrastructure;

/// <summary>
/// Permission keys (compile-time constants so they can be used in [HasPermission(...)]).
/// These strings are stored in the database (AspNetRoleClaims): never rename one that is already in use.
/// </summary>
public static class Perm
{
    public const string DashboardView = "dashboard.view";

    public const string UsersView = "users.view";
    public const string UsersBan = "users.ban";
    public const string UsersRoles = "users.roles";
    public const string UsersDelete = "users.delete";

    public const string RolesView = "roles.view";
    public const string RolesManage = "roles.manage";

    public const string PostsView = "posts.view";
    public const string PostsModerate = "posts.moderate";

    public const string ReportsView = "reports.view";
    public const string ReportsResolve = "reports.resolve";

    public const string CommentsView = "comments.view";
    public const string CommentsDelete = "comments.delete";

    public const string StoriesView = "stories.view";
    public const string StoriesDelete = "stories.delete";

    public const string HashtagsView = "hashtags.view";
    public const string HashtagsDelete = "hashtags.delete";

    public const string AnnouncementsSend = "announcements.send";

    public const string AuditView = "audit.view";

    public const string SettingsView = "settings.view";
    public const string SettingsManage = "settings.manage";
}

/// <summary>Keys of the settings declared by the built-in modules.</summary>
public static class SettingKeys
{
    public const string MaintenanceMode = "site.maintenanceMode";
    public const string MaintenanceMessage = "site.maintenanceMessage";
    public const string AdminPageSize = "admin.pageSize";
}
