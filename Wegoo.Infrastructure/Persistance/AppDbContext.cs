
namespace Wegoo.Infrastructure.Persistance
{
	public class AppDbContext : IdentityDbContext<ApplicationUser>
	{
		public AppDbContext(DbContextOptions<AppDbContext> options)
			: base(options)
		{
		}

		public DbSet<Post> Posts { get; set; }
		public DbSet<Story> Stories { get; set; }

		public DbSet<Like> Likes { get; set; }
		public DbSet<Comment> Comments { get; set; }
		public DbSet<Favourite> Favourites { get; set; }
		public DbSet<Report> Reports { get; set; }
		public DbSet<HiddenPost> HiddenPosts { get; set; }
		public DbSet<Hashtag> Hashtags { get; set; }
		public DbSet<PostHashtag> PostHashtags { get; set; }
		public DbSet<Friendship> Friendships { get; set; }
		public DbSet<FriendshipRequest> FriendshipRequests { get; set; }

        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<Follow> Follows { get; set; }

        // admin panel
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<SiteSetting> SiteSettings { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
		{

			// change on delete behaviour
			var cascadeFKs = builder.Model
				.GetEntityTypes().SelectMany(e => e.GetForeignKeys())
				.Where(fk => fk.DeleteBehavior == DeleteBehavior.Cascade && !fk.IsOwnership);

			foreach (var relationship in cascadeFKs)
			{
				relationship.DeleteBehavior = DeleteBehavior.Restrict;
			}


			builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

			base.OnModelCreating(builder);

			////customize the entity table names identity
			//builder.Entity<ApplicationUser>().ToTable("Users");
			//builder.Entity<ApplicationRole>().ToTable("Roles");
			//builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
			//builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
			//builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");

		}


	}
}
