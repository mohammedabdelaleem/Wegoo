namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class LikesConfigurations : IEntityTypeConfiguration<Like>
{
	public void Configure(EntityTypeBuilder<Like> builder)
	{
		
		builder.HasIndex(x => new { x.UserId, x.PostId }).IsUnique();

		// user has only one like for each post
		builder.HasKey(x => new { x.UserId, x.PostId });

		//// if a user has likes you can't delete a user 
		//// you need to manually clean up there likes first
		//builder
		//  .HasOne(x => x.User)
		//  .WithMany(x => x.Likes)
		//  .HasForeignKey(x => x.UserId)
		//     .OnDelete(DeleteBehavior.Restrict); ;

		////if a post has likes when deleting the post remove all likes related automatically
		//   builder
		//     .HasOne(x => x.Post)
		//     .WithMany(x => x.Likes)
		//     .HasForeignKey(x => x.PostId)
		//  .OnDelete(DeleteBehavior.Cascade);




	}
}
