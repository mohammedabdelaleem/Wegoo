using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedPostFavourites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Likes_Posts_PostId",
                table: "Likes");

            migrationBuilder.CreateTable(
                name: "Favourites",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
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

            migrationBuilder.InsertData(
                table: "Favourites",
                columns: new[] { "PostId", "UserId", "CreatedBy", "CreatedDate", "Id", "UpdatedBy", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "01978f6e-267c-7c96-b179-d2e08d73f69b", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 9, "01978f6e-267c-7c96-b179-d2e08d73f69b", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 1, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 10, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 1, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 2, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 1001, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 1, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 2, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 1001, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 2, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 3, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 1001, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 2, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 3, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 1001, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 3, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 4, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 3, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 4, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 4, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 5, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 4, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 5, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 5, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 6, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 5, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 6, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 6, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 7, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 6, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 7, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 7, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 8, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 7, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 8, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 8, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 9, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null },
                    { 10, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_PostId",
                table: "Favourites",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_Favourites_UserId_PostId",
                table: "Favourites",
                columns: new[] { "UserId", "PostId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Likes_Posts_PostId",
                table: "Likes",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Likes_Posts_PostId",
                table: "Likes");

            migrationBuilder.DropTable(
                name: "Favourites");

            migrationBuilder.AddForeignKey(
                name: "FK_Likes_Posts_PostId",
                table: "Likes",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
