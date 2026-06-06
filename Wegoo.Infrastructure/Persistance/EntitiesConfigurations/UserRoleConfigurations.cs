

namespace Wegoo.Infrastructure.Persistance.EntitiesConfigurations;

//If EF tries to insert into AspNetUserRoles but the user/role doesn’t exist yet, it may skip or cause migration failure.
public class UserRoleConfigurations : IEntityTypeConfiguration<IdentityUserRole<string>>
{
	public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
	{

//		builder.HasData(
//		new IdentityUserRole<string>
//		{
//			UserId = DefaultUsers.AdminId,
//			RoleId = DefaultRoles.AdminRoleId
//		},
//		new IdentityUserRole<string>
//		{
//			UserId = DefaultUsers.UserId,
//			RoleId = DefaultRoles.MemberRoleId
//		}
//			,
//		new IdentityUserRole<string>
//		{
//			UserId = DefaultUsers.UserId1,
//			RoleId = DefaultRoles.MemberRoleId
//		},
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId2, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId3, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId4, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId5, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId6, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId7, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId8, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId9, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId10, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId11, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId12, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId13, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId14, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.UserId15, RoleId = DefaultRoles.MemberRoleId },
//new IdentityUserRole<string> { UserId = DefaultUsers.DummyUserId, RoleId = DefaultRoles.MemberRoleId }

//		);
	}
}
