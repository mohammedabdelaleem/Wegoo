using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Wegoo.Infrastructure.Services;

namespace Wegoo.Web.Areas.Admin.Infrastructure;

// =====================================================================
//  Permission based authorization for the admin area.
//
//  Usage on a controller or action:
//      [HasPermission("users.ban")]
//
//  There is no need to register each permission: the policy is created on demand from its name.
//  The built-in Admin role passes every check.
// =====================================================================

/// <summary>Requires the signed-in user to hold the given admin permission.</summary>
public class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permission)
    {
        Policy = AdminPolicies.PermissionPrefix + permission;
    }
}

public class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}

public class AdminAccessRequirement : IAuthorizationRequirement { }

/// <summary>Builds "perm:xxx" policies on demand; everything else falls back to the normal provider.</summary>
public class AdminPolicyProvider(IOptions<AuthorizationOptions> options) : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider _fallback = new(options);

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => _fallback.GetDefaultPolicyAsync();

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => _fallback.GetFallbackPolicyAsync();

    public async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName == AdminPolicies.Access)
        {
            return new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new AdminAccessRequirement())
                .Build();
        }

        if (policyName.StartsWith(AdminPolicies.PermissionPrefix, StringComparison.Ordinal))
        {
            var permission = policyName[AdminPolicies.PermissionPrefix.Length..];

            return new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new PermissionRequirement(permission))
                .Build();
        }

        return await _fallback.GetPolicyAsync(policyName);
    }
}

public class PermissionHandler(IAdminPermissionService permissionService)
    : AuthorizationHandler<PermissionRequirement>
{
    private readonly IAdminPermissionService _permissionService = permissionService;

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (await _permissionService.HasPermissionAsync(context.User, requirement.Permission))
            context.Succeed(requirement);
    }
}

public class AdminAccessHandler(IAdminPermissionService permissionService)
    : AuthorizationHandler<AdminAccessRequirement>
{
    private readonly IAdminPermissionService _permissionService = permissionService;

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, AdminAccessRequirement requirement)
    {
        if (await _permissionService.HasAdminAccessAsync(context.User))
            context.Succeed(requirement);
    }
}
