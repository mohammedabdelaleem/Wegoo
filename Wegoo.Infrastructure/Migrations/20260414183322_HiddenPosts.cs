using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class HiddenPosts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "HiddenPosts",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_HiddenPosts_UserId_PostId",
                table: "HiddenPosts",
                columns: new[] { "UserId", "PostId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_HiddenPosts_UserId_PostId",
                table: "HiddenPosts");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "HiddenPosts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
