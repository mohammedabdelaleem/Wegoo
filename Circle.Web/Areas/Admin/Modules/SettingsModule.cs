using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Modules;

public class SettingsModule : IAdminModule
{
    public string Key => "settings";
    public string Title => "Settings";
    public string Icon => "bi-gear";
    public string Section => "System";
    public int Order => 110;
    public string Controller => "Settings";

    public IReadOnlyList<AdminPermission> Permissions =>
    [
        new(Perm.SettingsView, "View settings"),
        new(Perm.SettingsManage, "Change settings")
    ];

    public IReadOnlyList<AdminSettingDefinition> Settings =>
    [
        new(SettingKeys.MaintenanceMode, "Maintenance mode", SettingKind.Toggle, "false",
            "Visitors see a maintenance page. Admin staff and the sign-in pages keep working."),
        new(SettingKeys.MaintenanceMessage, "Maintenance message", SettingKind.TextArea,
            "We are doing some maintenance and will be back shortly.",
            "Shown to visitors while maintenance mode is on."),
        new(SettingKeys.AdminPageSize, "Rows per page in admin tables", SettingKind.Number, "20",
            "Between 5 and 100.")
    ];
}
