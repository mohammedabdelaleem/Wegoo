namespace Wegoo.Domain.DTOs.Admin;

// ---------------------------------------------------------------
// Shared result / paging types used by every admin module
// ---------------------------------------------------------------

public class PagedResult<T>
{
    public List<T> Items { get; set; } = [];
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }

    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

/// <summary>Outcome of an admin operation, with a message that can be shown to the admin.</summary>
public record ServiceResult(bool Success, string Message)
{
    public static ServiceResult Ok(string message = "Done.") => new(true, message);
    public static ServiceResult Fail(string message) => new(false, message);
}

// ---------------------------------------------------------------
// Analytics
// ---------------------------------------------------------------

public enum AnalyticsMetric
{
    Users,
    Posts,
    Comments,
    Likes,
    Reports
}

public class DailyPoint
{
    public DateTime Date { get; set; }
    public int Count { get; set; }
}

public class OverviewDto
{
    public int TotalUsers { get; set; }
    public int NewUsersLast7Days { get; set; }
    public int BannedUsers { get; set; }
    public int TotalPosts { get; set; }
    public int PostsToday { get; set; }
    public int TotalComments { get; set; }
    public int ActiveStories { get; set; }
    public int OpenReportedPosts { get; set; }
}

// ---------------------------------------------------------------
// Users & roles
// ---------------------------------------------------------------

public class UserFilter
{
    public string? Search { get; set; }

    /// <summary>all | active | banned | unconfirmed</summary>
    public string? Status { get; set; }

    public string? Role { get; set; }
}

public class AdminUserRowDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? ImageName { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool IsBanned { get; set; }
    public DateTimeOffset? BannedUntil { get; set; }
    public List<string> Roles { get; set; } = [];
    public int PostsCount { get; set; }
}

public class AdminUserDetailsDto : AdminUserRowDto
{
    public string? PhoneNumber { get; set; }
    public string? Bio { get; set; }
    public int CommentsCount { get; set; }
    public int LikesCount { get; set; }
    public int StoriesCount { get; set; }
    public int FriendsCount { get; set; }
    public int FollowersCount { get; set; }
    public int FollowingCount { get; set; }
    public int ReportsMade { get; set; }
    public int ReportsAgainst { get; set; }
}

public class AdminRoleRowDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public int UsersCount { get; set; }
    public int PermissionsCount { get; set; }
}

// ---------------------------------------------------------------
// Content moderation
// ---------------------------------------------------------------

public class PostFilter
{
    public string? Search { get; set; }

    /// <summary>all | active | deleted | reported | private</summary>
    public string? Status { get; set; }
}

public class AdminPostRowDto
{
    public int Id { get; set; }
    public string? Content { get; set; }
    public string? ImgName { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsPrivate { get; set; }
    public int NrOfReports { get; set; }
    public int LikesCount { get; set; }
    public int CommentsCount { get; set; }
}

public class AdminCommentRowDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public int PostId { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class AdminReportRowDto
{
    public string ReporterId { get; set; } = string.Empty;
    public string ReporterName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime ReportedAt { get; set; }
}

public class AdminPostDetailsDto
{
    public AdminPostRowDto Post { get; set; } = new();
    public List<AdminCommentRowDto> Comments { get; set; } = [];
    public List<AdminReportRowDto> Reports { get; set; } = [];
}

public class AdminStoryRowDto
{
    public int Id { get; set; }
    public string? ImgName { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public bool IsExpired { get; set; }
}

public class AdminHashtagRowDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Count { get; set; }
    public DateTime CreatedDate { get; set; }
}

// ---------------------------------------------------------------
// Audit log
// ---------------------------------------------------------------

public class AuditFilter
{
    public string? Module { get; set; }
    public string? Actor { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
