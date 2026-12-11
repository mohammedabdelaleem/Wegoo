using System.Security.Claims;
using Wegoo.Domain.DTOs.Admin;

namespace Wegoo.Infrastructure.Services;

public interface IAdminRoleService
{
    Task<List<AdminRoleRowDto>> GetRolesAsync(CancellationToken cancellationToken = default);
    Task<ApplicationRole?> GetRoleAsync(string roleId, CancellationToken cancellationToken = default);
    Task<HashSet<string>> GetPermissionsAsync(string roleId, CancellationToken cancellationToken = default);

    Task<ServiceResult> CreateAsync(ClaimsPrincipal actor, string name, CancellationToken cancellationToken = default);

    /// <summary>Roles that still have users cannot be deleted. The built-in roles can never be deleted.</summary>
    Task<ServiceResult> DeleteAsync(ClaimsPrincipal actor, string roleId, CancellationToken cancellationToken = default);

    /// <param name="knownPermissions">The permission keys declared by the admin modules; anything else is ignored.</param>
    Task<ServiceResult> SetPermissionsAsync(
        ClaimsPrincipal actor,
        string roleId,
        IEnumerable<string> permissions,
        IReadOnlySet<string> knownPermissions,
        CancellationToken cancellationToken = default);
}

public class AdminRoleService(
    AppDbContext context,
    RoleManager<ApplicationRole> roleManager,
    IAdminPermissionService permissionService,
    IAuditService audit) : IAdminRoleService
{
    private const string Module = "Roles";

    private readonly AppDbContext _context = context;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
    private readonly IAdminPermissionService _permissionService = permissionService;
    private readonly IAuditService _audit = audit;

    public async Task<List<AdminRoleRowDto>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        return await _roleManager.Roles
            .AsNoTracking()
            .Where(r => !r.IsDeleted)
            .OrderBy(r => r.Name)
            .Select(r => new AdminRoleRowDto
            {
                Id = r.Id,
                Name = r.Name!,
                IsDefault = r.IsDefault || r.Name == DefaultRoles.Admin || r.Name == DefaultRoles.Member,
                UsersCount = _context.UserRoles.Count(ur => ur.RoleId == r.Id),
                PermissionsCount = _context.RoleClaims.Count(c =>
                    c.RoleId == r.Id && c.ClaimType == AdminClaimTypes.Permission)
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ApplicationRole?> GetRoleAsync(string roleId, CancellationToken cancellationToken = default)
    {
        return await _roleManager.Roles
            .FirstOrDefaultAsync(r => r.Id == roleId && !r.IsDeleted, cancellationToken);
    }

    public async Task<HashSet<string>> GetPermissionsAsync(string roleId, CancellationToken cancellationToken = default)
    {
        var values = await _context.RoleClaims
            .AsNoTracking()
            .Where(c => c.RoleId == roleId && c.ClaimType == AdminClaimTypes.Permission)
            .Select(c => c.ClaimValue!)
            .ToListAsync(cancellationToken);

        return new HashSet<string>(values, StringComparer.OrdinalIgnoreCase);
    }

    public async Task<ServiceResult> CreateAsync(ClaimsPrincipal actor, string name, CancellationToken cancellationToken = default)
    {
        name = (name ?? string.Empty).Trim();

        if (name.Length < 2 || name.Length > 50)
            return ServiceResult.Fail("The role name must be between 2 and 50 characters.");

        if (await _roleManager.RoleExistsAsync(name))
            return ServiceResult.Fail("A role with this name already exists.");

        var role = new ApplicationRole { Name = name, CreatedAt = DateTime.UtcNow };

        var result = await _roleManager.CreateAsync(role);
        if (!result.Succeeded)
            return ServiceResult.Fail(result.Errors.FirstOrDefault()?.Description ?? "Could not create the role.");

        await _audit.LogAsync(Module, "Create", "Role", role.Id, $"Role \"{name}\" created", cancellationToken);

        return ServiceResult.Ok($"Role \"{name}\" created. Now choose its permissions.");
    }

    public async Task<ServiceResult> DeleteAsync(ClaimsPrincipal actor, string roleId, CancellationToken cancellationToken = default)
    {
        var role = await GetRoleAsync(roleId, cancellationToken);
        if (role is null)
            return ServiceResult.Fail("Role not found.");

        if (IsBuiltIn(role))
            return ServiceResult.Fail("The built-in roles cannot be deleted.");

        if (!CanEditRole(actor, role))
            return ServiceResult.Fail("You cannot delete a role you belong to.");

        var usersCount = await _context.UserRoles.CountAsync(ur => ur.RoleId == roleId, cancellationToken);
        if (usersCount > 0)
            return ServiceResult.Fail($"{usersCount} user(s) still have this role. Move them to another role first.");

        var name = role.Name!;

        var result = await _roleManager.DeleteAsync(role); // its permission claims go with it
        if (!result.Succeeded)
            return ServiceResult.Fail(result.Errors.FirstOrDefault()?.Description ?? "Could not delete the role.");

        _permissionService.InvalidateRole(name);

        await _audit.LogAsync(Module, "Delete", "Role", roleId, $"Role \"{name}\" deleted", cancellationToken);

        return ServiceResult.Ok($"Role \"{name}\" deleted.");
    }

    public async Task<ServiceResult> SetPermissionsAsync(
        ClaimsPrincipal actor,
        string roleId,
        IEnumerable<string> permissions,
        IReadOnlySet<string> knownPermissions,
        CancellationToken cancellationToken = default)
    {
        var role = await GetRoleAsync(roleId, cancellationToken);
        if (role is null)
            return ServiceResult.Fail("Role not found.");

        if (role.Name == DefaultRoles.Admin)
            return ServiceResult.Fail("The Admin role always has every permission and cannot be edited.");

        if (role.Name == DefaultRoles.Member || role.IsDefault)
            return ServiceResult.Fail("The default Member role is given to every user, so it cannot receive admin permissions.");

        if (!CanEditRole(actor, role))
            return ServiceResult.Fail("You cannot change the permissions of a role you belong to.");

        var wanted = permissions
            .Where(p => !string.IsNullOrWhiteSpace(p) && knownPermissions.Contains(p))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var existingClaims = (await _roleManager.GetClaimsAsync(role))
            .Where(c => c.Type == AdminClaimTypes.Permission)
            .ToList();

        var existing = existingClaims
            .Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var toAdd = wanted.Except(existing, StringComparer.OrdinalIgnoreCase).ToList();
        var toRemove = existingClaims.Where(c => !wanted.Contains(c.Value)).ToList();

        foreach (var claim in toRemove)
        {
            var removed = await _roleManager.RemoveClaimAsync(role, claim);
            if (!removed.Succeeded)
                return ServiceResult.Fail(removed.Errors.FirstOrDefault()?.Description ?? "Could not update permissions.");
        }

        foreach (var key in toAdd)
        {
            var added = await _roleManager.AddClaimAsync(role, new Claim(AdminClaimTypes.Permission, key));
            if (!added.Succeeded)
                return ServiceResult.Fail(added.Errors.FirstOrDefault()?.Description ?? "Could not update permissions.");
        }

        _permissionService.InvalidateRole(role.Name!);

        if (toAdd.Count > 0 || toRemove.Count > 0)
        {
            await _audit.LogAsync(Module, "Permissions updated", "Role", role.Id,
                $"{role.Name}: +[{string.Join(", ", toAdd)}] -[{string.Join(", ", toRemove.Select(c => c.Value))}]",
                cancellationToken);
        }

        return ServiceResult.Ok("Permissions saved.");
    }

    // -----------------------------------------------------------------

    private static bool IsBuiltIn(ApplicationRole role) =>
        role.IsDefault || role.Name == DefaultRoles.Admin || role.Name == DefaultRoles.Member;

    /// <summary>Non-admins may not edit a role they belong to (that would let them grant themselves more power).</summary>
    private static bool CanEditRole(ClaimsPrincipal actor, ApplicationRole role) =>
        actor.IsInRole(DefaultRoles.Admin) || !actor.IsInRole(role.Name!);
}
