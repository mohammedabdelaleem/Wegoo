namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class FriendshipConfigurations : IEntityTypeConfiguration<Friendship>
{
	public void Configure(EntityTypeBuilder<Friendship> builder)
	{
        builder.HasIndex(x => new { x.SenderId, x.ReciverId });

        builder.HasOne(x=>x.Sender)
			.WithMany()
			.HasForeignKey(x=>x.SenderId)
			.OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Reciver)
            .WithMany()
            .HasForeignKey(x => x.ReciverId)
            .OnDelete(DeleteBehavior.NoAction); // need to be difference --> not cascading

    }
}
