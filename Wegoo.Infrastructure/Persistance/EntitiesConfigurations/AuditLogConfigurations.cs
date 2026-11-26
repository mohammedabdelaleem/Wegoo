namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class AuditLogConfigurations : IEntityTypeConfiguration<AuditLog>
{
	public void Configure(EntityTypeBuilder<AuditLog> builder)
	{
		// the audit page is always sorted/filtered by time, then module
		builder.HasIndex(x => x.CreatedAt);
		builder.HasIndex(x => new { x.Module, x.CreatedAt });
	}
}
