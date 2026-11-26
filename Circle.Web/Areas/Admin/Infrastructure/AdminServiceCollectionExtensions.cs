using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Wegoo.Infrastructure.Services;

namespace Wegoo.Web.Areas.Admin.Infrastructure;

public static class AdminServiceCollectionExtensions
{
    /// <summary>Registers everything the admin panel needs. Modules are found automatically.</summary>
    public static IServiceCollection AddAdminPanel(this IServiceCollection services)
    {
        // every class that implements IAdminModule becomes a menu entry / permission group / settings group
        var moduleTypes = typeof(IAdminModule).Assembly
            .GetTypes()
            .Where(t => typeof(IAdminModule).IsAssignableFrom(t) && t is { IsAbstract: false, IsInterface: false });

        foreach (var type in moduleTypes)
            services.AddSingleton(typeof(IAdminModule), type);

        services.AddScoped<IAdminModuleRegistry, AdminModuleRegistry>();

        // permissions
        services.AddMemoryCache();
        services.AddHttpContextAccessor();
        services.AddSingleton<IAuthorizationPolicyProvider, AdminPolicyProvider>(); // replaces the default provider
        services.AddScoped<IAuthorizationHandler, PermissionHandler>();
        services.AddScoped<IAuthorizationHandler, AdminAccessHandler>();
        services.AddScoped<IAdminPermissionService, AdminPermissionService>();

        // services used by the admin controllers
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IAdminAnalyticsService, AdminAnalyticsService>();
        services.AddScoped<IAdminUserService, AdminUserService>();
        services.AddScoped<IAdminRoleService, AdminRoleService>();
        services.AddScoped<IAdminContentService, AdminContentService>();
        services.AddScoped<IAnnouncementService, AnnouncementService>();

        // A ban / role change calls UpdateSecurityStamp. By default the cookie is only re-checked every 30 minutes,
        // so a banned user could keep using the site for that long. Check every minute instead.
        services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(1));

        return services;
    }
}
