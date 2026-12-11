namespace Wegoo.Web.Areas.Admin.Infrastructure;

// =====================================================================
//  THE ADMIN MODULE SYSTEM
//
//  To add a feature to the admin panel you write ONE class that implements IAdminModule
//  (see Areas/Admin/Modules for examples) plus its controller and views. Nothing else:
//     - the sidebar entry appears automatically (only for users who hold its permission)
//     - its permissions appear in the role editor
//     - its settings appear on the Settings page
//     - its widgets appear on the dashboard
//  Modules are discovered by scanning this assembly at startup.
// =====================================================================

/// <summary>A single thing a role may be allowed to do, e.g. "users.ban".</summary>
/// <param name="Key">Stable identifier stored in the database. Never rename one that is in use.</param>
/// <param name="Label">Shown in the role editor.</param>
public record AdminPermission(string Key, string Label);

public enum SettingKind
{
    Text,
    TextArea,
    Number,
    Toggle
}

/// <summary>A runtime-editable setting declared by a module and rendered automatically on the Settings page.</summary>
public record AdminSettingDefinition(
    string Key,
    string Label,
    SettingKind Kind = SettingKind.Text,
    string DefaultValue = "",
    string? Help = null);

/// <summary>
/// A dashboard tile. It is rendered by an ordinary MVC view component, so it can show anything.
/// Columns uses the Bootstrap 12-column grid on large screens (3 = quarter, 6 = half, 12 = full width).
/// </summary>
public record AdminWidget(
    string ViewComponentName,
    int Columns = 6,
    int Order = 100,
    string? Permission = null);

public interface IAdminModule
{
    /// <summary>Unique short key, e.g. "users".</summary>
    string Key { get; }

    string Title { get; }

    /// <summary>Bootstrap Icons class, e.g. "bi-people".</summary>
    string Icon { get; }

    /// <summary>Sidebar group heading, e.g. "Community".</summary>
    string Section { get; }

    /// <summary>Position inside the sidebar (lower comes first).</summary>
    int Order { get; }

    /// <summary>Controller that is opened from the sidebar (Index action).</summary>
    string Controller { get; }

    /// <summary>
    /// Everything this module can be restricted by. The FIRST permission is the "view" permission:
    /// a user needs it to see the menu entry.
    /// </summary>
    IReadOnlyList<AdminPermission> Permissions { get; }

    /// <summary>Optional: if the module has nothing to configure, leave empty.</summary>
    IReadOnlyList<AdminSettingDefinition> Settings => [];

    /// <summary>Optional: dashboard widgets.</summary>
    IReadOnlyList<AdminWidget> Widgets => [];

    /// <summary>Optional: shows a small count bubble next to the menu entry (e.g. open reports). Return null for none.</summary>
    Task<int?> GetBadgeAsync(IServiceProvider services, CancellationToken cancellationToken) => Task.FromResult<int?>(null);
}

/// <summary>What the layout needs to draw one sidebar entry.</summary>
public record AdminMenuEntry(
    string Key,
    string Title,
    string Icon,
    string Controller,
    int Order,
    int? Badge);

public record AdminMenuSection(string Title, List<AdminMenuEntry> Entries);
