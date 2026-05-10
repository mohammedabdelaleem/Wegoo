namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class FriendshipRequsetConfigurations : IEntityTypeConfiguration<FriendshipRequest>
{
	public void Configure(EntityTypeBuilder<FriendshipRequest> builder)
	{
        builder.HasIndex(x => new { x.SenderId, x.ReciverId });

        builder.HasOne(x => x.Sender)
            .WithMany()
            .HasForeignKey(x => x.SenderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Reciver)
            .WithMany()
            .HasForeignKey(x => x.ReciverId)
            .OnDelete(DeleteBehavior.NoAction); // need to be difference --> not cascading


    }
}
