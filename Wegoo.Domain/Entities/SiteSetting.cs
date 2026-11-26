namespace Wegoo.Domain.Entities;

/// <summary>
/// Simple key/value application setting that admins can change at runtime.
/// Which keys exist (label, type, default) is declared by admin modules; this table only stores the values.
/// </summary>
public class SiteSetting
{
    [Key, MaxLength(100)]
    public string Key { get; set; } = string.Empty;

    public string? Value { get; set; }

    public DateTime UpdatedAt { get; set; }

    [MaxLength(300)]
    public string? UpdatedBy { get; set; }
}
