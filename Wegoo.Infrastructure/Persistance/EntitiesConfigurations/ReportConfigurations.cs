namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class ReportConfigurations : IEntityTypeConfiguration<Report>
{
	public void Configure(EntityTypeBuilder<Report> builder)
	{
		
		builder.HasIndex(x => new { x.UserId, x.PostId }).IsUnique();

		// user has only one like for each post
		builder.HasKey(x => new { x.UserId, x.PostId });
	
	}
}
