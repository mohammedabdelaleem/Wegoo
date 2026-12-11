using System.Security.Claims;
using Wegoo.Domain.DTOs.Admin;
using Wegoo.Utilities.Extensions;

namespace Wegoo.Infrastructure.Services;

public interface IAdminUserService
{
    Task<PagedResult<AdminUserRowDto>> GetPagedAsync(UserFilter filter, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<AdminUserDetailsDto?> GetDetailsAsync(string userId, CancellationToken cancellationToken = default);
    Task<List<string>> GetAssignableRolesAsync(ClaimsPrincipal actor, CancellationToken cancellationToken = default);

    /// <param name="until">null = permanent</param>
    Task<ServiceResult> BanAsync(ClaimsPrincipal actor, string userId, DateTimeOffset? until, string? reason, CancellationToken cancellationToken = default);
    Task<ServiceResult> UnbanAsync(ClaimsPrincipal actor, string userId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SetRolesAsync(ClaimsPrincipal actor, string userId, IEnumerable<string> roles, CancellationToken cancellationToken = default);
    Task<ServiceResult> ConfirmEmailAsync(ClaimsPrincipal actor, string userId, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes the account and everything it owns (posts, comments, likes, friendships, ...).</summary>
    Task<ServiceResult> DeleteAsync(ClaimsPrincipal actor, string userId, CancellationToken cancellationToken = default);
}

public class AdminUserService(
    AppDbContext context,
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    IAuditService audit,
    IFileService fileService) : IAdminUserService
{
    private const string Module = "Users";

    private readonly AppDbContext _context = context;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
    private readonly IAuditService _audit = audit;
    private readonly IFileService _fileService = fileService;

    // -----------------------------------------------------------------
    // Reading
    // -----------------------------------------------------------------

    public async Task<PagedResult<AdminUserRowDto>> GetPagedAsync(
        UserFilter filter, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var query = _context.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(u =>
                u.FullName.Contains(term) ||
                (u.Email != null && u.Email.Contains(term)));
        }

        switch (filter.Status?.ToLowerInvariant())
        {
            case "banned":
                query = query.Where(u => u.LockoutEnd != null && u.LockoutEnd > now);
                break;
            case "active":
                query = query.Where(u => u.LockoutEnd == null || u.LockoutEnd <= now);
                break;
            case "unconfirmed":
                query = query.Where(u => !u.EmailConfirmed);
                break;
        }

        if (!string.IsNullOrWhiteSpace(filter.Role))
        {
            var roleName = filter.Role;
            var roleId = await _roleManager.Roles
                .Where(r => r.Name == roleName)
                .Select(r => r.Id)
                .FirstOrDefaultAsync(cancellationToken);

            query = roleId is null
                ? query.Where(_ => false)
                : query.Where(u => _context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == roleId));
        }

        var paged = await query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new AdminUserRowDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                ImageName = u.ImageName,
                CreatedAt = u.CreatedAt,
                EmailConfirmed = u.EmailConfirmed,
                IsBanned = u.LockoutEnd != null && u.LockoutEnd > now,
                BannedUntil = u.LockoutEnd,
                PostsCount = u.Posts.Count(p => !p.IsDeleted)
            })
            .ToPagedAsync(page, pageSize, cancellationToken);

        await FillRolesAsync(paged.Items, cancellationToken);

        return paged;
    }

    public async Task<AdminUserDetailsDto?> GetDetailsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;

        var user = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new AdminUserDetailsDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Bio = u.Bio,
                ImageName = u.ImageName,
                CreatedAt = u.CreatedAt,
                EmailConfirmed = u.EmailConfirmed,
                IsBanned = u.LockoutEnd != null && u.LockoutEnd > now,
                BannedUntil = u.LockoutEnd,
                PostsCount = u.Posts.Count(p => !p.IsDeleted),
                CommentsCount = u.Comments.Count,
                LikesCount = u.Likes.Count,
                StoriesCount = u.Stories.Count
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
            return null;

        user.FriendsCount = await _context.Friendships
            .CountAsync(f => f.SenderId == userId || f.ReciverId == userId, cancellationToken);
        user.FollowersCount = await _context.Follows
            .CountAsync(f => f.FollowingId == userId, cancellationToken);
        user.FollowingCount = await _context.Follows
            .CountAsync(f => f.FollowerId == userId, cancellationToken);
        user.ReportsMade = await _context.Reports
            .CountAsync(r => r.UserId == userId, cancellationToken);
        user.ReportsAgainst = await _context.Reports
            .CountAsync(r => r.Post.UserId == userId && !r.IsDeleted, cancellationToken);

        await FillRolesAsync([user], cancellationToken);

        return user;
    }

    public async Task<List<string>> GetAssignableRolesAsync(ClaimsPrincipal actor, CancellationToken cancellationToken = default)
    {
        var roles = await _roleManager.Roles
            .Where(r => !r.IsDeleted)
            .OrderBy(r => r.Name)
            .Select(r => r.Name!)
            .ToListAsync(cancellationToken);

        // Only an Admin may hand out the Admin role.
        if (!actor.IsInRole(DefaultRoles.Admin))
            roles.RemoveAll(r => r == DefaultRoles.Admin);

        return roles;
    }

    // -----------------------------------------------------------------
    // Ban / unban
    // -----------------------------------------------------------------

    public async Task<ServiceResult> BanAsync(
        ClaimsPrincipal actor, string userId, DateTimeOffset? until, string? reason,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return ServiceResult.Fail("User not found.");

        var guard = await CheckCanManageAsync(actor, user, "ban");
        if (guard is not null)
            return guard;

        if (until.HasValue && until.Value <= DateTimeOffset.UtcNow)
            return ServiceResult.Fail("The ban end date must be in the future.");

        await _userManager.SetLockoutEnabledAsync(user, true);
        var result = await _userManager.SetLockoutEndDateAsync(user, until ?? DateTimeOffset.MaxValue);
        if (!result.Succeeded)
            return ServiceResult.Fail(FirstError(result));

        // invalidates the user's existing sign-in cookie, so the ban applies without waiting for them to log out
        await _userManager.UpdateSecurityStampAsync(user);

        await _audit.LogAsync(Module, "Ban", "User", user.Id,
            $"{user.FullName} banned {(until.HasValue ? "until " + until.Value.UtcDateTime.ToString("u") : "permanently")}" +
            (string.IsNullOrWhiteSpace(reason) ? "" : $". Reason: {reason.Trim()}"),
            cancellationToken);

        return ServiceResult.Ok($"{user.FullName} was banned.");
    }

    public async Task<ServiceResult> UnbanAsync(ClaimsPrincipal actor, string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return ServiceResult.Fail("User not found.");

        var guard = await CheckCanManageAsync(actor, user, "unban");
        if (guard is not null)
            return guard;

        var result = await _userManager.SetLockoutEndDateAsync(user, null);
        if (!result.Succeeded)
            return ServiceResult.Fail(FirstError(result));

        await _userManager.ResetAccessFailedCountAsync(user);

        await _audit.LogAsync(Module, "Unban", "User", user.Id, $"{user.FullName} was unbanned", cancellationToken);

        return ServiceResult.Ok($"{user.FullName} was unbanned.");
    }

    // -----------------------------------------------------------------
    // Roles
    // -----------------------------------------------------------------

    public async Task<ServiceResult> SetRolesAsync(
        ClaimsPrincipal actor, string userId, IEnumerable<string> roles, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return ServiceResult.Fail("User not found.");

        var guard = await CheckCanManageAsync(actor, user, "change the roles of");
        if (guard is not null)
            return guard;

        var requested = roles
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        // only roles that exist (never create roles from posted values)
        var validRoles = await _roleManager.Roles
            .Where(r => !r.IsDeleted)
            .Select(r => r.Name!)
            .ToListAsync(cancellationToken);

        var target = validRoles
            .Where(r => requested.Contains(r, StringComparer.OrdinalIgnoreCase))
            .ToList();

        // every user keeps at least the Member role
        if (target.Count == 0)
            target.Add(DefaultRoles.Member);

        var current = (await _userManager.GetRolesAsync(user)).ToList();

        var toAdd = target.Except(current, StringComparer.OrdinalIgnoreCase).ToList();
        var toRemove = current.Except(target, StringComparer.OrdinalIgnoreCase).ToList();

        // Granting or removing Admin is reserved for Admins.
        var touchesAdmin = toAdd.Contains(DefaultRoles.Admin) || toRemove.Contains(DefaultRoles.Admin);
        if (touchesAdmin && !actor.IsInRole(DefaultRoles.Admin))
            return ServiceResult.Fail("Only an Admin can grant or remove the Admin role.");

        if (toRemove.Contains(DefaultRoles.Admin) && await IsLastAdminAsync(user.Id, cancellationToken))
            return ServiceResult.Fail("You cannot remove the Admin role from the last administrator.");

        if (toRemove.Contains(DefaultRoles.Admin) && user.Id == actor.GetUserId())
            return ServiceResult.Fail("You cannot remove your own Admin role.");

        if (toAdd.Count > 0)
        {
            var add = await _userManager.AddToRolesAsync(user, toAdd);
            if (!add.Succeeded)
                return ServiceResult.Fail(FirstError(add));
        }

        if (toRemove.Count > 0)
        {
            var remove = await _userManager.RemoveFromRolesAsync(user, toRemove);
            if (!remove.Succeeded)
                return ServiceResult.Fail(FirstError(remove));
        }

        if (toAdd.Count > 0 || toRemove.Count > 0)
        {
            // the user's sign-in cookie carries role claims: refresh them
            await _userManager.UpdateSecurityStampAsync(user);

            await _audit.LogAsync(Module, "Roles changed", "User", user.Id,
                $"{user.FullName}: added [{string.Join(", ", toAdd)}], removed [{string.Join(", ", toRemove)}]",
                cancellationToken);
        }

        return ServiceResult.Ok("Roles updated.");
    }

    public async Task<ServiceResult> ConfirmEmailAsync(ClaimsPrincipal actor, string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return ServiceResult.Fail("User not found.");

        if (user.EmailConfirmed)
            return ServiceResult.Ok("Email was already confirmed.");

        user.EmailConfirmed = true;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return ServiceResult.Fail(FirstError(result));

        await _audit.LogAsync(Module, "Email confirmed", "User", user.Id, user.FullName, cancellationToken);

        return ServiceResult.Ok("Email marked as confirmed.");
    }

    // -----------------------------------------------------------------
    // Delete
    // -----------------------------------------------------------------

    public async Task<ServiceResult> DeleteAsync(ClaimsPrincipal actor, string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return ServiceResult.Fail("User not found.");

        var guard = await CheckCanManageAsync(actor, user, "delete");
        if (guard is not null)
            return guard;

        if (await _userManager.IsInRoleAsync(user, DefaultRoles.Admin))
            return ServiceResult.Fail("Administrators cannot be deleted. Remove the Admin role first.");

        var name = user.FullName;
        var imageName = user.ImageName;

        var strategy = _context.Database.CreateExecutionStrategy();

        string? error = null;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            // 1) everything attached to this user's posts
            var postIds = _context.Posts.Where(p => p.UserId == userId).Select(p => p.Id);

            await _context.PostHashtags.Where(x => postIds.Contains(x.PostId)).ExecuteDeleteAsync(cancellationToken);
            await _context.Likes.Where(x => postIds.Contains(x.PostId)).ExecuteDeleteAsync(cancellationToken);
            await _context.Favourites.Where(x => postIds.Contains(x.PostId)).ExecuteDeleteAsync(cancellationToken);
            await _context.Comments.Where(x => postIds.Contains(x.PostId)).ExecuteDeleteAsync(cancellationToken);
            await _context.Reports.Where(x => postIds.Contains(x.PostId)).ExecuteDeleteAsync(cancellationToken);
            await _context.HiddenPosts.Where(x => postIds.Contains(x.PostId)).ExecuteDeleteAsync(cancellationToken);
            await _context.Notifications.Where(x => x.PostId != null && postIds.Contains(x.PostId.Value)).ExecuteDeleteAsync(cancellationToken);

            // 2) the posts themselves
            await _context.Posts.Where(p => p.UserId == userId).ExecuteDeleteAsync(cancellationToken);

            // 3) this user's activity on other people's content
            await _context.Likes.Where(x => x.UserId == userId).ExecuteDeleteAsync(cancellationToken);
            await _context.Favourites.Where(x => x.UserId == userId).ExecuteDeleteAsync(cancellationToken);
            await _context.Comments.Where(x => x.UserId == userId).ExecuteDeleteAsync(cancellationToken);
            await _context.Reports.Where(x => x.UserId == userId).ExecuteDeleteAsync(cancellationToken);
            await _context.HiddenPosts.Where(x => x.UserId == userId).ExecuteDeleteAsync(cancellationToken);

            // 4) social graph, stories, notifications
            await _context.Follows.Where(x => x.FollowerId == userId || x.FollowingId == userId).ExecuteDeleteAsync(cancellationToken);
            await _context.Friendships.Where(x => x.SenderId == userId || x.ReciverId == userId).ExecuteDeleteAsync(cancellationToken);
            await _context.FriendshipRequests.Where(x => x.SenderId == userId || x.ReciverId == userId).ExecuteDeleteAsync(cancellationToken);
            await _context.Stories.Where(x => x.UserId == userId).ExecuteDeleteAsync(cancellationToken);
            await _context.Notifications.Where(x => x.RecieverId == userId || x.SenderId == userId).ExecuteDeleteAsync(cancellationToken);

            // 5) the account (Identity removes its roles/claims/logins)
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                error = FirstError(result);
                await transaction.RollbackAsync(cancellationToken);
                return;
            }

            await transaction.CommitAsync(cancellationToken);
        });

        if (error is not null)
            return ServiceResult.Fail(error);

        // profile picture (never the shared default image)
        if (!string.IsNullOrWhiteSpace(imageName) && imageName != "profile.jpg")
        {
            try { _fileService.DeleteImage("Users", imageName); } catch { /* a missing file must not fail the delete */ }
        }

        await _audit.LogAsync(Module, "Delete", "User", userId, $"{name} and all their content were deleted", cancellationToken);

        return ServiceResult.Ok($"{name} was deleted.");
    }

    // -----------------------------------------------------------------
    // Helpers
    // -----------------------------------------------------------------

    /// <summary>Rules that apply to every action on another account. Returns a failure, or null when allowed.</summary>
    private async Task<ServiceResult?> CheckCanManageAsync(ClaimsPrincipal actor, ApplicationUser target, string verb)
    {
        if (target.Id == actor.GetUserId())
            return ServiceResult.Fail($"You cannot {verb} your own account here.");

        // a non-Admin staff member can never act on an Admin
        if (!actor.IsInRole(DefaultRoles.Admin) && await _userManager.IsInRoleAsync(target, DefaultRoles.Admin))
            return ServiceResult.Fail($"Only an Admin can {verb} an administrator.");

        return null;
    }

    private async Task<bool> IsLastAdminAsync(string userId, CancellationToken cancellationToken)
    {
        var admins = await _userManager.GetUsersInRoleAsync(DefaultRoles.Admin);
        return admins.Count(a => a.Id != userId) == 0;
    }

    private async Task FillRolesAsync(List<AdminUserRowDto> users, CancellationToken cancellationToken)
    {
        if (users.Count == 0)
            return;

        var ids = users.Select(u => u.Id).ToList();

        var pairs = await (
            from ur in _context.UserRoles
            join r in _context.Roles on ur.RoleId equals r.Id
            where ids.Contains(ur.UserId)
            select new { ur.UserId, RoleName = r.Name! }
        ).ToListAsync(cancellationToken);

        var byUser = pairs
            .GroupBy(p => p.UserId)
            .ToDictionary(g => g.Key, g => g.Select(p => p.RoleName).OrderBy(n => n).ToList());

        foreach (var user in users)
            user.Roles = byUser.TryGetValue(user.Id, out var names) ? names : [];
    }

    private static string FirstError(IdentityResult result) =>
        result.Errors.FirstOrDefault()?.Description ?? "The operation failed.";
}
