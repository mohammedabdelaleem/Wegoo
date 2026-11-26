# Admin panel

Area: `Circle.Web/Areas/Admin` (Bootstrap 5, responsive). Everything is permission based.

## First-time setup
1. Create the migration and update the database (two new tables: `AuditLogs`, `SiteSettings`):
   `dotnet ef migrations add AddAdminPanel -p Wegoo.Infrastructure -s Circle.Web` then `dotnet ef database update`.
2. Sign in as a user in the `Admin` role (it passes every check).
3. Roles & permissions -> create e.g. `Moderator`, tick what it may do, assign it to users.
   A role with at least one permission can open the panel; the menu only shows what the user may use.

## Add a feature (the module system)
1. Add a class implementing `IAdminModule` in `Areas/Admin/Modules` (key, title, icon, section, order, controller, permissions).
   The **first** permission is the one that shows the menu entry.
2. Add the controller (`[HasPermission("yourmodule.view")]`, derive from `AdminControllerBase`) and its views.
3. Done. The class is discovered automatically: sidebar entry, role-editor permissions appear on their own.

Optional on the module:
- `Settings` -> shown and saved on the Settings page (kinds: Text, TextArea, Number, Toggle). Read with `ISettingsService`.
- `Widgets` -> dashboard tiles; each is a normal view component (see `ViewComponents/AdminWidgets.cs`).
- `GetBadgeAsync` -> count bubble in the menu.

Log important actions with `IAuditService.LogAsync(module, action, entityType, entityId, details)`.

## Built-in modules
Dashboard, Users (ban/unban, roles, delete), Roles & permissions, Posts, Reports, Comments, Stories, Hashtags,
Announcements (notification to everyone or a role), Audit log, Settings (maintenance mode, page size).

## Safety rules built in
Only Admins can grant/remove the Admin role; nobody edits their own role's permissions; the last Admin cannot be
removed/banned/deleted; Admin and Member roles can't be deleted; all POSTs are antiforgery protected.
