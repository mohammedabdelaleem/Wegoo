using Wegoo.Web.Areas.Admin.Infrastructure;
using Wegoo.Web.Areas.Admin.Models;

namespace Wegoo.Web.Areas.Admin.Controllers;

[HasPermission(Perm.SettingsView)]
public class SettingsController(
    ISettingsService settingsService,
    IAdminModuleRegistry registry,
    IAuditService auditService,
    IAdminPermissionService permissionService) : AdminControllerBase
{
    private readonly ISettingsService _settingsService = settingsService;
    private readonly IAdminModuleRegistry _registry = registry;
    private readonly IAuditService _auditService = auditService;
    private readonly IAdminPermissionService _permissionService = permissionService;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(new SettingsVm
        {
            Groups = BuildGroups(),
            Values = await _settingsService.GetAllAsync(cancellationToken),
            CanManage = await _permissionService.HasPermissionAsync(User, Perm.SettingsManage, cancellationToken)
        });
    }

    [HttpPost, HasPermission(Perm.SettingsManage)]
    public async Task<IActionResult> Index(IFormCollection form, CancellationToken cancellationToken)
    {
        var current = await _settingsService.GetAllAsync(cancellationToken);
        var changed = new List<string>();
        var errors = new List<string>();

        // only keys declared by modules are accepted; anything else in the form is ignored
        foreach (var definition in _registry.Modules.SelectMany(m => m.Settings))
        {
            var field = "setting:" + definition.Key;
            if (!form.TryGetValue(field, out var posted))
                continue;

            // checkboxes post a hidden "false" first and "true" second when ticked: the last value wins
            var value = (posted.LastOrDefault() ?? string.Empty).Trim();

            switch (definition.Kind)
            {
                case SettingKind.Toggle:
                    value = bool.TryParse(value, out var flag) && flag ? "true" : "false";
                    break;

                case SettingKind.Number:
                    if (!int.TryParse(value, out var number))
                    {
                        errors.Add($"\"{definition.Label}\" must be a number.");
                        continue;
                    }

                    if (definition.Key == SettingKeys.AdminPageSize && (number < 5 || number > 100))
                    {
                        errors.Add($"\"{definition.Label}\" must be between 5 and 100.");
                        continue;
                    }

                    value = number.ToString();
                    break;
            }

            if (value.Length > 1000)
            {
                errors.Add($"\"{definition.Label}\" is too long.");
                continue;
            }

            current.TryGetValue(definition.Key, out var existing);
            var before = string.IsNullOrEmpty(existing) ? definition.DefaultValue : existing;

            if (before == value)
                continue;

            await _settingsService.SetAsync(definition.Key, value, User.Identity?.Name, cancellationToken);
            changed.Add($"{definition.Label}: \"{before}\" -> \"{value}\"");
        }

        if (changed.Count > 0)
            await _auditService.LogAsync("Settings", "Updated", "Settings", null, string.Join("; ", changed), cancellationToken);

        if (errors.Count > 0)
            NotifyError(string.Join(" ", errors));
        else
            NotifySuccess(changed.Count > 0 ? "Settings saved." : "Nothing to save: no setting was changed.");

        return RedirectToAction(nameof(Index));
    }

    /// <summary>One card per module that declares settings.</summary>
    private List<SettingGroup> BuildGroups() =>
        _registry.Modules
            .Where(m => m.Settings.Count > 0)
            .Select(m => new SettingGroup(m.Title, m.Settings.ToList()))
            .ToList();
}
