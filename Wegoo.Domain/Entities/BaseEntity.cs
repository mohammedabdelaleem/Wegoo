namespace Wegoo.Domain.Entities;

public abstract class BaseEntity
{
	public int Id { get; set; }

	[MaxLength(80)]
	public string CreatedBy { get; set; } = "admin";

    [MaxLength(80)]
    public string? UpdatedBy { get; set; }

	public DateTime CreatedDate { get; set; }
	public DateTime? UpdatedDate { get; set; }

}