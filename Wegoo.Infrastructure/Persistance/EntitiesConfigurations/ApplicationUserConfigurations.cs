

namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

public class ApplicationUserConfigurations : IEntityTypeConfiguration<ApplicationUser>
{
	public void Configure(EntityTypeBuilder<ApplicationUser> builder)
	{
		builder.HasData(new ApplicationUser
		{
			Id = DefaultUsers.AdminId,
			FullName = DefaultUsers.AdminName,
			Email = DefaultUsers.AdminEmail,
			NormalizedEmail = DefaultUsers.AdminEmail.ToUpper(),
			UserName = DefaultUsers.AdminEmail,
			NormalizedUserName = DefaultUsers.AdminEmail.ToUpper(),
			ConcurrencyStamp = DefaultUsers.AdminConcurrencyStamp,
			SecurityStamp = DefaultUsers.AdminSecurityStamp,
			EmailConfirmed = true, // don't forget this , We don't need default admin to sign in
			PasswordHash = DefaultUsers.AdminPasswordHash,
			PhoneNumber =DefaultUsers.AdminPhoneNumber ,
			ImageName = "admin.png",
			CreatedAt = new DateTime(2026,12,10),
            Bio = "Kol haga tamama… zaheran 😅"
        },
		new ApplicationUser
		{
			Id = DefaultUsers.UserId,
			FullName = DefaultUsers.UserName,
			Email = DefaultUsers.UserEmail,
			NormalizedEmail = DefaultUsers.UserEmail.ToUpper(),
			UserName = DefaultUsers.UserEmail,
			NormalizedUserName = DefaultUsers.UserEmail.ToUpper(),
			ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp,
			SecurityStamp = DefaultUsers.UserSecurityStamp,
			EmailConfirmed = true, 
			PasswordHash = DefaultUsers.UserPasswordHash,
			PhoneNumber = DefaultUsers.UserPhoneNumber,
			ImageName = "user.jpg",
			CreatedAt = new DateTime(2026, 12, 10),
            Bio = "Building my path one step at a time 🚀"
        },
        new ApplicationUser
        {
          Id = DefaultUsers.UserId1,
          FullName = DefaultUsers.UserName1,
          Email = DefaultUsers.UserEmail1,
          NormalizedEmail = DefaultUsers.UserEmail1.ToUpper(),
          UserName = DefaultUsers.UserEmail1,
          NormalizedUserName = DefaultUsers.UserEmail1.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp1,
          SecurityStamp = DefaultUsers.UserSecurityStamp1,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash1,
          PhoneNumber = DefaultUsers.UserPhoneNumber1,
          ImageName = "user1.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
            Bio = "Just here to share moments ✨"
        },
        new ApplicationUser
        {
          Id = DefaultUsers.UserId2,
          FullName = DefaultUsers.UserName2,
          Email = DefaultUsers.UserEmail2,
          NormalizedEmail = DefaultUsers.UserEmail2.ToUpper(),
          UserName = DefaultUsers.UserEmail2,
          NormalizedUserName = DefaultUsers.UserEmail2.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp2,
          SecurityStamp = DefaultUsers.UserSecurityStamp2,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash2,
          PhoneNumber = DefaultUsers.UserPhoneNumber2,
          ImageName = "user2.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Living, learning, growing 🌱"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId3,
          FullName = DefaultUsers.UserName3,
          Email = DefaultUsers.UserEmail3,
          NormalizedEmail = DefaultUsers.UserEmail3.ToUpper(),
          UserName = DefaultUsers.UserEmail3,
          NormalizedUserName = DefaultUsers.UserEmail3.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp3,
          SecurityStamp = DefaultUsers.UserSecurityStamp3,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash3,
          PhoneNumber = DefaultUsers.UserPhoneNumber3,
          ImageName = "user3.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
            Bio = "Simplicity is the ultimate goal"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId4,
          FullName = DefaultUsers.UserName4,
          Email = DefaultUsers.UserEmail4,
          NormalizedEmail = DefaultUsers.UserEmail4.ToUpper(),
          UserName = DefaultUsers.UserEmail4,
          NormalizedUserName = DefaultUsers.UserEmail4.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp4,
          SecurityStamp = DefaultUsers.UserSecurityStamp4,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash4,
          PhoneNumber = DefaultUsers.UserPhoneNumber4,
          ImageName = "user4.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Creating my own story"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId5,
          FullName = DefaultUsers.UserName5,
          Email = DefaultUsers.UserEmail5,
          NormalizedEmail = DefaultUsers.UserEmail5.ToUpper(),
          UserName = DefaultUsers.UserEmail5,
          NormalizedUserName = DefaultUsers.UserEmail5.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp5,
          SecurityStamp = DefaultUsers.UserSecurityStamp5,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash5,
          PhoneNumber = DefaultUsers.UserPhoneNumber5,
          ImageName = "user5.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Turning coffee into code ☕💻"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId6,
          FullName = DefaultUsers.UserName6,
          Email = DefaultUsers.UserEmail6,
          NormalizedEmail = DefaultUsers.UserEmail6.ToUpper(),
          UserName = DefaultUsers.UserEmail6,
          NormalizedUserName = DefaultUsers.UserEmail6.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp6,
          SecurityStamp = DefaultUsers.UserSecurityStamp6,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash6,
          PhoneNumber = DefaultUsers.UserPhoneNumber6,
          ImageName = "user6.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Debugging life one bug at a time"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId7,
          FullName = DefaultUsers.UserName7,
          Email = DefaultUsers.UserEmail7,
          NormalizedEmail = DefaultUsers.UserEmail7.ToUpper(),
          UserName = DefaultUsers.UserEmail7,
          NormalizedUserName = DefaultUsers.UserEmail7.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp7,
          SecurityStamp = DefaultUsers.UserSecurityStamp7,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash7,
          PhoneNumber = DefaultUsers.UserPhoneNumber7,
          ImageName = "user7.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "ASP.NET dev building cool things"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId8,
          FullName = DefaultUsers.UserName8,
          Email = DefaultUsers.UserEmail8,
          NormalizedEmail = DefaultUsers.UserEmail8.ToUpper(),
          UserName = DefaultUsers.UserEmail8,
          NormalizedUserName = DefaultUsers.UserEmail8.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp8,
          SecurityStamp = DefaultUsers.UserSecurityStamp8,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash8,
          PhoneNumber = DefaultUsers.UserPhoneNumber8,
          ImageName = "user8.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Code. Learn. Repeat."
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId9,
          FullName = DefaultUsers.UserName9,
          Email = DefaultUsers.UserEmail9,
          NormalizedEmail = DefaultUsers.UserEmail9.ToUpper(),
          UserName = DefaultUsers.UserEmail9,
          NormalizedUserName = DefaultUsers.UserEmail9.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp9,
          SecurityStamp = DefaultUsers.UserSecurityStamp9,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash9,
          PhoneNumber = DefaultUsers.UserPhoneNumber9,
          ImageName = "user9.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Backend mind, frontend curiosity"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId10,
          FullName = DefaultUsers.UserName10,
          Email = DefaultUsers.UserEmail10,
          NormalizedEmail = DefaultUsers.UserEmail10.ToUpper(),
          UserName = DefaultUsers.UserEmail10,
          NormalizedUserName = DefaultUsers.UserEmail10.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp10,
          SecurityStamp = DefaultUsers.UserSecurityStamp10,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash10,
          PhoneNumber = DefaultUsers.UserPhoneNumber10,
          ImageName = "user10.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Dreams don’t work unless you do 💪"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId11,
          FullName = DefaultUsers.UserName11,
          Email = DefaultUsers.UserEmail11,
          NormalizedEmail = DefaultUsers.UserEmail11.ToUpper(),
          UserName = DefaultUsers.UserEmail11,
          NormalizedUserName = DefaultUsers.UserEmail11.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp11,
          SecurityStamp = DefaultUsers.UserSecurityStamp11,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash11,
          PhoneNumber = DefaultUsers.UserPhoneNumber11,
          ImageName = "user11.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Progress over perfection"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId12,
          FullName = DefaultUsers.UserName12,
          Email = DefaultUsers.UserEmail12,
          NormalizedEmail = DefaultUsers.UserEmail12.ToUpper(),
          UserName = DefaultUsers.UserEmail12,
          NormalizedUserName = DefaultUsers.UserEmail12.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp12,
          SecurityStamp = DefaultUsers.UserSecurityStamp,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash12,
          PhoneNumber = DefaultUsers.UserPhoneNumber12,
          ImageName = "user12.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Small steps lead to big results"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId13,
          FullName = DefaultUsers.UserName13,
          Email = DefaultUsers.UserEmail13,
          NormalizedEmail = DefaultUsers.UserEmail13.ToUpper(),
          UserName = DefaultUsers.UserEmail13,
          NormalizedUserName = DefaultUsers.UserEmail13.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp13,
          SecurityStamp = DefaultUsers.UserSecurityStamp13,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash13,
          PhoneNumber = DefaultUsers.UserPhoneNumber13,
          ImageName = "user13.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Discipline beats motivation"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId14,
          FullName = DefaultUsers.UserName14,
          Email = DefaultUsers.UserEmail14,
          NormalizedEmail = DefaultUsers.UserEmail14.ToUpper(),
          UserName = DefaultUsers.UserEmail14,
          NormalizedUserName = DefaultUsers.UserEmail14.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp14,
          SecurityStamp = DefaultUsers.UserSecurityStamp14,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash14,
          PhoneNumber = DefaultUsers.UserPhoneNumber14,
          ImageName = "user14.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "Mesh 3aref ana ba3mel eh bas makamel 🤷‍♂️"
        }
,
        new ApplicationUser
        {
          Id = DefaultUsers.UserId15,
          FullName = DefaultUsers.UserName15,
          Email = DefaultUsers.UserEmail15,
          NormalizedEmail = DefaultUsers.UserEmail15.ToUpper(),
          UserName = DefaultUsers.UserEmail15,
          NormalizedUserName = DefaultUsers.UserEmail15.ToUpper(),
          ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp15,
          SecurityStamp = DefaultUsers.UserSecurityStamp15,
          EmailConfirmed = true,
          PasswordHash = DefaultUsers.UserPasswordHash15,
          PhoneNumber = DefaultUsers.UserPhoneNumber15,
          ImageName = "user15.jpg",
          CreatedAt = new DateTime(2026, 12, 10),
Bio= "3ayesh el youm bel youm"
        }
		,
		new ApplicationUser
		{
			Id = DefaultUsers.DummyUserId,
			FullName = DefaultUsers.DummyUserName,
			Email = DefaultUsers.DummyUserEmail,
			NormalizedEmail = DefaultUsers.DummyUserEmail.ToUpper(),
			UserName = DefaultUsers.DummyUserEmail,
			NormalizedUserName = DefaultUsers.DummyUserEmail.ToUpper(),
			ConcurrencyStamp = DefaultUsers.DummyUserConcurrencyStamp,
			SecurityStamp = DefaultUsers.DummyUserSecurityStamp,
			EmailConfirmed = true,
			PasswordHash = DefaultUsers.DummyUserPasswordHash,
			PhoneNumber = DefaultUsers.DummyUserPhoneNumber,
			ImageName = "profile.jpg",
			CreatedAt = new DateTime(2026, 12, 10),
Bio= "Just trying to survive in this life ya3ni 😂"
        }


		);

	builder
	  .HasMany(x => x.Posts)
	  .WithOne(x => x.User)
	  .HasForeignKey(x => x.UserId);

    builder.HasMany(x => x.Comments)
      .WithOne(x => x.User)
      .HasForeignKey(x => x.UserId)
      .OnDelete(DeleteBehavior.Cascade);


        builder.HasMany(x => x.Stories)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId);
    }
}
