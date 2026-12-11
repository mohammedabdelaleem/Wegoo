using Microsoft.AspNetCore.Authorization;
using Wegoo.Domain.DTOs.Admin;

namespace Wegoo.Web.Areas.Admin.Infrastructure;

/// <summary>
/// Base class of every admin controller.
///  - area routing
///  - only people with admin access get in (each action adds its own [HasPermission])
///  - every POST/PUT/DELETE is protected against CSRF automatically
/// </summary>
[Area("Admin")]
[Authorize(Policy = AdminPolicies.Access)]
[AutoValidateAntiforgeryToken]
public abstract class AdminControllerBase : Controller
{
    public const string SuccessKey = "admin.success";
    public const string ErrorKey = "admin.error";

    /// <summary>Shows the result of an operation as a banner on the next page.</summary>
    protected void Notify(ServiceResult result) =>
        TempData[result.Success ? SuccessKey : ErrorKey] = result.Message;

    protected void NotifySuccess(string message) => TempData[SuccessKey] = message;

    protected void NotifyError(string message) => TempData[ErrorKey] = message;

    /// <summary>Goes back to the page the form came from (only local URLs are accepted), otherwise to the fallback action.</summary>
    protected IActionResult RedirectBack(string? returnUrl, string fallbackAction, object? routeValues = null)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction(fallbackAction, routeValues);
    }

    /// <summary>Rows per page in admin tables (editable on the Settings page).</summary>
    protected async Task<int> GetPageSizeAsync(CancellationToken cancellationToken = default)
    {
        var settings = HttpContext.RequestServices.GetRequiredService<ISettingsService>();
        var size = await settings.GetIntAsync(SettingKeys.AdminPageSize, 20, cancellationToken);
        return Math.Clamp(size, 5, 100);
    }
}
