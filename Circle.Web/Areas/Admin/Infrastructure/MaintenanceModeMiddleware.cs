using System.Net;
using Wegoo.Infrastructure.Services;

namespace Wegoo.Web.Areas.Admin.Infrastructure;

/// <summary>
/// When "Maintenance mode" is switched on in the admin Settings, visitors get a 503 page.
/// Admin staff, the sign-in pages and the notification hub keep working so the site can be switched back on.
/// Static files are served earlier in the pipeline and are not affected.
/// </summary>
public class MaintenanceModeMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task InvokeAsync(HttpContext context, ISettingsService settings, IAdminPermissionService permissions)
    {
        var path = context.Request.Path;

        var exempt =
            path.StartsWithSegments("/Admin", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWithSegments("/Auth", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWithSegments("/notificationHub", StringComparison.OrdinalIgnoreCase);

        if (!exempt &&
            await settings.GetBoolAsync(SettingKeys.MaintenanceMode, false, context.RequestAborted) &&
            !await permissions.HasAdminAccessAsync(context.User, context.RequestAborted))
        {
            var message = await settings.GetAsync(
                SettingKeys.MaintenanceMessage,
                "We are doing some maintenance and will be back shortly.",
                context.RequestAborted);

            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Response.Headers.RetryAfter = "600";
            context.Response.ContentType = "text/html; charset=utf-8";

            await context.Response.WriteAsync($$"""
                <!DOCTYPE html>
                <html lang="en"><head>
                <meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
                <title>Wegoo - Maintenance</title>
                <style>
                  body{margin:0;min-height:100vh;display:flex;align-items:center;justify-content:center;
                       font-family:system-ui,-apple-system,Segoe UI,Roboto,sans-serif;background:#f4f6fb;color:#1f2937;text-align:center;padding:24px}
                  .box{max-width:460px}
                  h1{font-size:1.6rem;margin:0 0 12px}
                  p{line-height:1.6;color:#4b5563;margin:0}
                </style></head>
                <body><div class="box"><h1>We'll be right back</h1><p>{{WebUtility.HtmlEncode(message)}}</p></div></body></html>
                """);
            return;
        }

        await _next(context);
    }
}
