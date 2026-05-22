namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class CommentConfigurations : IEntityTypeConfiguration<Comment>
{
	public void Configure(EntityTypeBuilder<Comment> builder)
	{
		// todo: before publish please stard id from 1,2,3  

		builder.HasData(
	new Comment
	{
		Id = 1,
		Content = "Nice post!",
		UserId = "01978f6e-267c-7c96-b179-d2e08d73f69b",
		PostId = 1,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	new Comment
	{
		Id = 2,
		Content = "Great content 👌",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001",
		PostId = 2,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 3,
		Content = "Very helpful!",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002",
		PostId = 3,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 4,
		Content = "Keep going 🔥",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003",
		PostId = 4,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 5,
		Content = "Loved this!",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004",
		PostId = 5,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	new Comment
	{
		Id = 6,
		Content = "Amazing!",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005",
		PostId = 6,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 7,
		Content = "So cool 😎",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006",
		PostId = 7,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 8,
		Content = "Interesting idea",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007",
		PostId = 8,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 9,
		Content = "Well explained",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008",
		PostId = 9,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 10,
		Content = "Good job 👍",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009",
		PostId = 10,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	new Comment
	{
		Id = 11,
		Content = "Nice effort",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010",
		PostId = 1,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 12,
		Content = "Very clear",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011",
		PostId = 2,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 13,
		Content = "Helpful 👍",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012",
		PostId = 3,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 14,
		Content = "Awesome!",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013",
		PostId = 4,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 15,
		Content = "Keep it up",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014",
		PostId = 5,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},

	new Comment
	{
		Id = 16,
		Content = "Nice explanation",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015",
		PostId = 6,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 17,
		Content = "Loved it ❤️",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016",
		PostId = 7,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 18,
		Content = "Great!",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c",
		PostId = 8,
		CreatedDate = new DateTime(2026, 3, 27),
		CreatedBy = "Admin"
	},
	new Comment
	{
		Id = 19,
		Content = "This is really useful!",
		UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001",
		PostId = 1
	},
	new Comment { Id = 20, Content = "I like this idea", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002", PostId = 2 },

	new Comment { Id = 21, Content = "Very creative 👏", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003", PostId = 3 },
	new Comment { Id = 22, Content = "Nice details!", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004", PostId = 4 },
	new Comment { Id = 23, Content = "Thanks for sharing", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005", PostId = 5 },

	new Comment { Id = 24, Content = "Helpful content 👍", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006", PostId = 6 },
	new Comment { Id = 25, Content = "Well written", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007", PostId = 7 },
	new Comment { Id = 26, Content = "Clear explanation", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008", PostId = 8 },

	new Comment { Id = 27, Content = "Awesome post!", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009", PostId = 9 },
	new Comment { Id = 28, Content = "Keep posting 🔥", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010", PostId = 10 },

	new Comment { Id = 29, Content = "Very insightful", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011", PostId = 10 },
	new Comment { Id = 30, Content = "Loved the explanation", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012", PostId = 10 },

	new Comment { Id = 31, Content = "Brilliant 👌", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013", PostId = 1 },
	new Comment { Id = 32, Content = "Nice structure", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014", PostId = 2 },

	new Comment { Id = 33, Content = "Very informative", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015", PostId = 3 },
	new Comment { Id = 34, Content = "Good explanation 👍", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016", PostId = 4 },

	new Comment { Id = 35, Content = "Nice one!", UserId = "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c", PostId = 5 },
	new Comment { Id = 36, Content = "Keep improving 💪", UserId = "01978f6e-267c-7c96-b179-d2e08d73f69b", PostId = 6 }

);
	}
}
