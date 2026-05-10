using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class friendship_request_index : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Friendships_SenderId",
                table: "Friendships");

            migrationBuilder.DropIndex(
                name: "IX_FriendshipRequests_SenderId",
                table: "FriendshipRequests");

            migrationBuilder.CreateIndex(
                name: "IX_Friendships_SenderId_ReciverId",
                table: "Friendships",
                columns: new[] { "SenderId", "ReciverId" });

            migrationBuilder.CreateIndex(
                name: "IX_FriendshipRequests_SenderId_ReciverId",
                table: "FriendshipRequests",
                columns: new[] { "SenderId", "ReciverId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Friendships_SenderId_ReciverId",
                table: "Friendships");

            migrationBuilder.DropIndex(
                name: "IX_FriendshipRequests_SenderId_ReciverId",
                table: "FriendshipRequests");

            migrationBuilder.CreateIndex(
                name: "IX_Friendships_SenderId",
                table: "Friendships",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_FriendshipRequests_SenderId",
                table: "FriendshipRequests",
                column: "SenderId");
        }
    }
}
