using Wegoo.Domain.DTOs.Admin;
using Wegoo.Web.Areas.Admin.Infrastructure;

namespace Wegoo.Web.Areas.Admin.Models;

public class UsersIndexVm
{
    public UserFilter Filter { get; set; } = new();
    public PagedResult<AdminUserRowDto> Result { get; set; } = new();
    public List<string> Roles { get; set; } = [];
}

public class UserDetailsVm
{
    public AdminUserDetailsDto User { get; set; } = new();
    public List<string> AssignableRoles { get; set; } = [];
    public bool IsSelf { get; set; }
    public bool CanBan { get; set; }
    public bool CanChangeRoles { get; set; }
    public bool CanDelete { get; set; }
    public bool IsAdminAccount { get; set; }
}

public class RolesIndexVm
{
    public List<AdminRoleRowDto> Roles { get; set; } = [];
    public bool CanManage { get; set; }
}

public class RolePermissionsVm
{
    public ApplicationRole Role { get; set; } = new();
    public IReadOnlyList<IAdminModule> Modules { get; set; } = [];
    public HashSet<string> Granted { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>True when the permissions cannot be edited (and why).</summary>
    public string? LockedReason { get; set; }
    public bool CanManage { get; set; }
}

public class PostsIndexVm
{
    public PostFilter Filter { get; set; } = new();
    public PagedResult<AdminPostRowDto> Result { get; set; } = new();
}

public class SettingsVm
{
    public List<SettingGroup> Groups { get; set; } = [];
    public Dictionary<string, string?> Values { get; set; } = [];
    public bool CanManage { get; set; }
}

public record SettingGroup(string Title, List<AdminSettingDefinition> Items);

public class AnnouncementsVm
{
    public List<string> Roles { get; set; } = [];
    public PagedResult<AuditLog> History { get; set; } = new();
}

public class AuditIndexVm
{
    public AuditFilter Filter { get; set; } = new();
    public PagedResult<AuditLog> Result { get; set; } = new();
    public List<string> Modules { get; set; } = [];
}

/// <summary>Data for the pager partial: keeps the current filters in the links.</summary>
public class PagerVm
{
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public int PageSize { get; set; }
}
