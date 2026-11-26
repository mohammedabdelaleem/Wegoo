namespace Wegoo.Domain.Entities;

/// <summary>
/// One row per admin action (who did what to which record, and when).
/// Deliberately has no foreign keys, so the history survives even if the user or record is deleted.
/// </summary>
public class AuditLog
{
    public long Id { get; set; }

    /// <summary>UTC time of the action.</summary>
    public DateTime CreatedAt { get; set; }

    [MaxLength(255)]
    public string ActorId { get; set; } = string.Empty;

    [MaxLength(300)]
    public string ActorName { get; set; } = string.Empty;

    /// <summary>Admin module key/title, e.g. "Users", "Posts", "Roles".</summary>
    [MaxLength(80)]
    public string Module { get; set; } = string.Empty;

    /// <summary>What happened, e.g. "Ban", "Delete", "Permissions updated".</summary>
    [MaxLength(80)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? EntityType { get; set; }

    [MaxLength(255)]
    public string? EntityId { get; set; }

    [MaxLength(1000)]
    public string? Details { get; set; }

    [MaxLength(64)]
    public string? IpAddress { get; set; }
}
