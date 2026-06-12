using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addedPostId_NotificationTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PostId",
                table: "Notifications",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c",
                column: "ImageName",
                value: "user.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PostId",
                table: "Notifications");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c",
                column: "ImageName",
                value: ".jpg");
        }
    }
}
