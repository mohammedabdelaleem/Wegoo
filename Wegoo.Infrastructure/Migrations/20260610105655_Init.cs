using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ImageName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDisabled = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hashtags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hashtags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HiddenPosts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HiddenPosts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecieverId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SenderFullName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SenderImageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(255)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Follows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FollowerId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FollowingId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Follows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Follows_AspNetUsers_FollowerId",
                        column: x => x.FollowerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Follows_AspNetUsers_FollowingId",
                        column: x => x.FollowingId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FriendshipRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ReciverId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FriendshipRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FriendshipRequests_AspNetUsers_ReciverId",
                        column: x => x.ReciverId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FriendshipRequests_AspNetUsers_SenderId",
                        column: x => x.SenderId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Friendships",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ReciverId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Friendships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Friendships_AspNetUsers_ReciverId",
                        column: x => x.ReciverId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Friendships_AspNetUsers_SenderId",
                        column: x => x.SenderId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Posts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImgName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NrOfReports = table.Column<int>(type: "int", nullable: false),
                    IsPrivate = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Posts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Posts_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Stories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImgName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Stories_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Favourites",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favourites", x => new { x.UserId, x.PostId });
                    table.ForeignKey(
                        name: "FK_Favourites_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Favourites_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Likes",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Likes", x => new { x.UserId, x.PostId });
                    table.ForeignKey(
                        name: "FK_Likes_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Likes_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PostHashtags",
                columns: table => new
                {
                    PostId = table.Column<int>(type: "int", nullable: false),
                    HashtagId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostHashtags", x => new { x.HashtagId, x.PostId });
                    table.ForeignKey(
                        name: "FK_PostHashtags_Hashtags_HashtagId",
                        column: x => x.HashtagId,
                        principalTable: "Hashtags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PostHashtags_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => new { x.UserId, x.PostId });
                    table.ForeignKey(
                        name: "FK_Reports_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reports_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "Discriminator", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "01979187-c392-77be-89d1-ffe5c2623fae", "01979187-c392-77be-89d1-ffe6910b4102", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ApplicationRole", false, false, "Admin", "ADMIN" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "01979187-c392-77be-89d1-ffe8850dfea6", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ApplicationRole", true, false, "Member", "MEMBER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Bio", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FullName", "ImageName", "IsDisabled", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "01978f6e-267c-7c96-b179-d2e08d73f69b", 0, "Kol haga tamama… zaheran 😅", "01078f6e-267c-7c96-b179-d2e127b3bb2c", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@wegoo.com", true, "wegoo admin", "admin.png", false, false, null, "ADMIN@WEGOO.COM", "ADMIN@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030608090", false, "35744942C16C49B9B2300A03094FAF85", false, "admin@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001", 0, "Just here to share moments ✨", "b63b1db4-7a34-4c1a-93c1-83f312cd1001", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user1@wegoo.com", true, "user 1", "1.jpg", false, false, null, "USER1@WEGOO.COM", "USER1@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632201", false, "A92F1E67F4514B47B2A2C0D384C92A01", false, "user1@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002", 0, "Living, learning, growing 🌱", "b63b1db4-7a34-4c1a-93c1-83f312cd1002", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user2@wegoo.com", true, "user 2", "2.jpg", false, false, null, "USER2@WEGOO.COM", "USER2@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632202", false, "A92F1E67F4514B47B2A2C0D384C92A02", false, "user2@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003", 0, "Simplicity is the ultimate goal", "b63b1db4-7a34-4c1a-93c1-83f312cd1003", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user3@wegoo.com", true, "user 3", "3.jpg", false, false, null, "USER3@WEGOO.COM", "USER3@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632203", false, "A92F1E67F4514B47B2A2C0D384C92A03", false, "user3@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004", 0, "Creating my own story", "b63b1db4-7a34-4c1a-93c1-83f312cd1004", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user4@wegoo.com", true, "user 4", "4.jpg", false, false, null, "USER4@WEGOO.COM", "USER4@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632204", false, "A92F1E67F4514B47B2A2C0D384C92A04", false, "user4@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005", 0, "Turning coffee into code ☕💻", "b63b1db4-7a34-4c1a-93c1-83f312cd1005", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user5@wegoo.com", true, "user 5", "5.jpg", false, false, null, "USER5@WEGOO.COM", "USER5@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632205", false, "A92F1E67F4514B47B2A2C0D384C92A05", false, "user5@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006", 0, "Debugging life one bug at a time", "b63b1db4-7a34-4c1a-93c1-83f312cd1006", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user6@wegoo.com", true, "user 6", "6.jpg", false, false, null, "USER6@WEGOO.COM", "USER6@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632206", false, "A92F1E67F4514B47B2A2C0D384C92A06", false, "user6@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007", 0, "ASP.NET dev building cool things", "b63b1db4-7a34-4c1a-93c1-83f312cd1007", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user7@wegoo.com", true, "user 7", "7.jpg", false, false, null, "USER7@WEGOO.COM", "USER7@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632207", false, "A92F1E67F4514B47B2A2C0D384C92A07", false, "user7@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008", 0, "Code. Learn. Repeat.", "b63b1db4-7a34-4c1a-93c1-83f312cd1008", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user8@wegoo.com", true, "user 8", "8.jpg", false, false, null, "USER8@WEGOO.COM", "USER8@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632208", false, "A92F1E67F4514B47B2A2C0D384C92A08", false, "user8@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009", 0, "Backend mind, frontend curiosity", "b63b1db4-7a34-4c1a-93c1-83f312cd1009", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user9@wegoo.com", true, "user 9", "9.jpg", false, false, null, "USER9@WEGOO.COM", "USER9@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632209", false, "A92F1E67F4514B47B2A2C0D384C92A09", false, "user9@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010", 0, "Dreams don’t work unless you do 💪", "b63b1db4-7a34-4c1a-93c1-83f312cd1010", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user10@wegoo.com", true, "user 10", "10.jpg", false, false, null, "USER10@WEGOO.COM", "USER10@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632210", false, "A92F1E67F4514B47B2A2C0D384C92A10", false, "user10@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011", 0, "Progress over perfection", "b63b1db4-7a34-4c1a-93c1-83f312cd1011", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user11@wegoo.com", true, "user 11", "11.jpg", false, false, null, "USER11@WEGOO.COM", "USER11@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632211", false, "A92F1E67F4514B47B2A2C0D384C92A11", false, "user11@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012", 0, "Small steps lead to big results", "b63b1db4-7a34-4c1a-93c1-83f312cd1012", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user12@wegoo.com", true, "user 12", "12.jpg", false, false, null, "USER12@WEGOO.COM", "USER12@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632212", false, "A92F1E67F4514B47B2A2C0D384C92A7D", false, "user12@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013", 0, "Discipline beats motivation", "b63b1db4-7a34-4c1a-93c1-83f312cd1013", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user13@wegoo.com", true, "user 13", "13.jpg", false, false, null, "USER13@WEGOO.COM", "USER13@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632213", false, "A92F1E67F4514B47B2A2C0D384C92A13", false, "user13@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014", 0, "Mesh 3aref ana ba3mel eh bas makamel 🤷‍♂️", "b63b1db4-7a34-4c1a-93c1-83f312cd1014", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user14@wegoo.com", true, "user 14", "14.jpg", false, false, null, "USER14@WEGOO.COM", "USER14@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632214", false, "A92F1E67F4514B47B2A2C0D384C92A14", false, "user14@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015", 0, "3ayesh el youm bel youm", "b63b1db4-7a34-4c1a-93c1-83f312cd1015", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user15@wegoo.com", true, "user 15", "15.jpg", false, false, null, "USER15@WEGOO.COM", "USER15@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632215", false, "A92F1E67F4514B47B2A2C0D384C92A15", false, "user15@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016", 0, "Just trying to survive in this life ya3ni 😂", "b63b1db4-7a34-4c1a-93c1-83f312cd1016", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "dummy@wegoo.com", true, "dummy user", "profile.jpg", false, false, null, "DUMMY@WEGOO.COM", "DUMMY@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632216", false, "A92F1E67F4514B47B2A2C0D384C92A16", false, "dummy@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c", 0, "Building my path one step at a time 🚀", "b63b1db4-7a34-4c1a-93c1-83f312cd12d7", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user@wegoo.com", true, "wegoo user", ".jpg", false, false, null, "USER@WEGOO.COM", "USER@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632200", false, "A92F1E67F4514B47B2A2C0D384C92A7D", false, "user@wegoo.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "01979187-c392-77be-89d1-ffe5c2623fae", "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" }
                });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "Content", "CreatedBy", "CreatedDate", "ImgName", "IsDeleted", "IsPrivate", "NrOfReports", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[,]
                {
                    { 1, "Today I finally started working on my social media application using ASP.NET\r\n        Core and JavaScript, and honestly it feels amazing to see everything coming together step by step after all the\r\n        planning and learning.🌍", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "1.jpg", false, false, 0, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 2, "My journey in web development has been full of challenges, but every bug I fix and every feature I build makes me more confident and motivated to keep improving my skills.", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "2.jpg", false, false, 0, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 3, "I spent the whole day debugging an issue in Entity Framework Core, and even though it was frustrating at first, I learned a lot about how relationships and migrations actually work behind the scenes.", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "3.jpg", false, false, 0, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 4, "Nothing beats the feeling of writing clean code, organizing your project structure properly, and seeing your application run smoothly without errors after hours of hard work.", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 5, "Working on both frontend and backend at the same time is not easy, but it really helps me understand how everything connects together in a real-world application.", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 6, "Sometimes I feel overwhelmed by the amount of things I need to learn as a developer, but I remind myself that consistency and daily practice will eventually lead me to where I want to be.", "User1", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "4.jpg", false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 7, "Today I improved the UI of my application and added some animations, and it made a huge difference in how the app feels and how users might interact with it.", "User1", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 8, "I really enjoy solving complex problems in programming because it pushes me to think differently and explore new approaches that I wouldn’t normally consider.", "User1", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 9, "Building a full-stack application from scratch is one of the most challenging things I have done, but it is also one of the most rewarding experiences in my learning journey.", "User1", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 10, "I am trying to focus more on writing maintainable and scalable code instead of just making things work, because I know this will make a big difference in real projects.", "User1", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 11, "Learning Docker has completely changed how I think about deploying applications and managing development environments.", "User2", new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" },
                    { 12, "Today I spent some time optimizing database queries and the performance improvement was more noticeable than I expected.", "User2", new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" },
                    { 13, "Every project teaches me something new, and that is one of the reasons I enjoy software development so much.", "User2", new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" },
                    { 14, "Understanding design patterns has helped me write cleaner and more maintainable code in large projects.", "User2", new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" },
                    { 15, "I enjoy collaborating with other developers because it exposes me to different perspectives and solutions.", "User2", new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" },
                    { 16, "Small improvements every day eventually lead to significant progress over time.", "User3", new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" },
                    { 17, "Today I practiced building APIs and learned several new techniques for handling errors properly.", "User3", new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" },
                    { 18, "Writing automated tests gives me confidence that my application will continue working after future changes.", "User3", new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" },
                    { 19, "One of my goals this year is to become better at system design and software architecture.", "User3", new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" },
                    { 20, "I like reviewing old code because it helps me see how much I have improved over time.", "User3", new DateTime(2026, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" },
                    { 21, "Today I learned more about authentication and authorization in web applications.", "User4", new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" },
                    { 22, "The more I practice coding, the more comfortable I become with solving unfamiliar problems.", "User4", new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" },
                    { 23, "Building side projects is one of the best ways to gain practical experience.", "User4", new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" },
                    { 24, "I spent time refactoring code today and the project became much easier to understand.", "User4", new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" },
                    { 25, "Continuous learning is one of the most important parts of being a developer.", "User4", new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" },
                    { 26, "I started exploring cloud technologies and it opened up many new possibilities for deployment.", "User5", new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" },
                    { 27, "Debugging can be frustrating, but it often teaches the most valuable lessons.", "User5", new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" },
                    { 28, "Today I improved the accessibility of my application to make it more user friendly.", "User5", new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" },
                    { 29, "Good documentation can save hours of confusion for future developers.", "User5", new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" },
                    { 30, "Today I learned a useful shortcut that significantly improved my productivity.", "User5", new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" },
                    { 31, "Today I learned more about distributed systems and how load balancing helps improve application reliability and scalability.", "User6", new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005" },
                    { 32, "I spent some time studying software architecture patterns and gained a better understanding of how large applications are structured.", "User7", new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006" },
                    { 33, "Building projects from scratch continues to be the best way for me to apply concepts and improve my development skills.", "User8", new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007" },
                    { 34, "Today I explored caching techniques and learned how they can significantly improve application performance.", "User9", new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008" },
                    { 35, "One thing I enjoy about programming is that there is always something new to learn and experiment with.", "User10", new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009" },
                    { 36, "I worked on improving the responsiveness of my application's user interface and the experience feels much smoother now.", "User11", new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010" },
                    { 37, "Reading code written by experienced developers has helped me discover better practices and coding techniques.", "User12", new DateTime(2026, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011" },
                    { 38, "Today I focused on writing cleaner and more maintainable code instead of rushing to complete features.", "User13", new DateTime(2026, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012" },
                    { 39, "Consistency is one of the most important factors in learning software development, and I try to practice every day.", "User14", new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_PostId",
                table: "Comments",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId",
                table: "Comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_PostId",
                table: "Favourites",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId_PostId",
                table: "Favourites",
                columns: new[] { "UserId", "PostId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Follows_FollowerId_FollowingId",
                table: "Follows",
                columns: new[] { "FollowerId", "FollowingId" });

            migrationBuilder.CreateIndex(
                name: "IX_Follows_FollowingId",
                table: "Follows",
                column: "FollowingId");

            migrationBuilder.CreateIndex(
                name: "IX_FriendshipRequests_ReciverId",
                table: "FriendshipRequests",
                column: "ReciverId");

            migrationBuilder.CreateIndex(
                name: "IX_FriendshipRequests_SenderId_ReciverId",
                table: "FriendshipRequests",
                columns: new[] { "SenderId", "ReciverId" });

            migrationBuilder.CreateIndex(
                name: "IX_Friendships_ReciverId",
                table: "Friendships",
                column: "ReciverId");

            migrationBuilder.CreateIndex(
                name: "IX_Friendships_SenderId_ReciverId",
                table: "Friendships",
                columns: new[] { "SenderId", "ReciverId" });

            migrationBuilder.CreateIndex(
                name: "IX_HiddenPosts_UserId_PostId",
                table: "HiddenPosts",
                columns: new[] { "UserId", "PostId" });

            migrationBuilder.CreateIndex(
                name: "IX_Likes_PostId",
                table: "Likes",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_Likes_UserId_PostId",
                table: "Likes",
                columns: new[] { "UserId", "PostId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PostHashtags_HashtagId_PostId",
                table: "PostHashtags",
                columns: new[] { "HashtagId", "PostId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PostHashtags_PostId",
                table: "PostHashtags",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_Posts_UserId",
                table: "Posts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_PostId",
                table: "Reports",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_UserId_PostId",
                table: "Reports",
                columns: new[] { "UserId", "PostId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stories_UserId",
                table: "Stories",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Favourites");

            migrationBuilder.DropTable(
                name: "Follows");

            migrationBuilder.DropTable(
                name: "FriendshipRequests");

            migrationBuilder.DropTable(
                name: "Friendships");

            migrationBuilder.DropTable(
                name: "HiddenPosts");

            migrationBuilder.DropTable(
                name: "Likes");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "PostHashtags");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "Stories");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Hashtags");

            migrationBuilder.DropTable(
                name: "Posts");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
