namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class PostHashtagConfigurations : IEntityTypeConfiguration<PostHashtag>
{
	public void Configure(EntityTypeBuilder<PostHashtag> builder)
	{
		
		builder.HasIndex(x => new { x.HashtagId, x.PostId }).IsUnique();

		// user has only one like for each post
		builder.HasKey(x => new { x.HashtagId, x.PostId });

		builder.HasOne(x => x.Post)
			.WithMany(x => x.postHashtags)
			.HasForeignKey(x => x.PostId);

        builder.HasOne(x => x.Hashtag)
            .WithMany(x => x.postHashtags)
            .HasForeignKey(x => x.HashtagId);

    }
}
