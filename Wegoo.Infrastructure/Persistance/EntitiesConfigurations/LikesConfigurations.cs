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




		builder.HasData(
	// Post 1
	new Like
	{
		Id = 0,
		UserId = "01978f6e-267c-7c96-b179-d2e08d73f69b",
		PostId = 1,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001",
		PostId = 1,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	// Post 2
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002",
		PostId = 2,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003",
		PostId = 2,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	// Post 3
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004",
		PostId = 3,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005",
		PostId = 3,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	// Post 4
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006",
		PostId = 4,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007",
		PostId = 4,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	// Post 5
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008",
		PostId = 5,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009",
		PostId = 5,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	// Post 6
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010",
		PostId = 6,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011",
		PostId = 6,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	// Post 7
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012",
		PostId = 7,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013",
		PostId = 7,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	// Post 8
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014",
		PostId = 8,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015",
		PostId = 8,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	// Post 9
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016",
		PostId = 9,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	// Post 10
	new Like
	{
		Id = 0,
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c",
		PostId = 10,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	}
	,
	// Post 1 extra
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002", PostId = 1 },
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003", PostId = 1 },

	// Post 2 extra
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004", PostId = 2 },
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005", PostId = 2 },

	// Post 3 extra
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006", PostId = 3 },
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007", PostId = 3 },

	// Post 4 extra
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008", PostId = 4 },
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009", PostId = 4 },

	// Post 5 extra
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010", PostId = 5 },
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011", PostId = 5 },

	// Post 6 extra
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012", PostId = 6 },
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013", PostId = 6 },

	// Post 7 extra
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014", PostId = 7 },
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015", PostId = 7 },

	// Post 8 extra
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016", PostId = 8 },

	// Post 9 extra
	new Like { Id = 0, UserId = "01978f6e-267c-7c96-b179-d2e08d73f69b", PostId = 9 },

	// Post 10 extra
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001", PostId = 10 },

	// Special Post 1001 🔥
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002", PostId = 1001 },
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003", PostId = 1001 },
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004", PostId = 1001 },
	new Like { Id = 0, UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005", PostId = 1001 }

);	
	}
}
