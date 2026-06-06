namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class FavouriteConfigurations : IEntityTypeConfiguration<Favourite>
{
	public void Configure(EntityTypeBuilder<Favourite> builder)
	{
		
		builder.HasIndex(x => new { x.UserId, x.PostId }).IsUnique();

		// user has only one like for each post
		builder.HasKey(x => new { x.UserId, x.PostId });

		


	}
}
