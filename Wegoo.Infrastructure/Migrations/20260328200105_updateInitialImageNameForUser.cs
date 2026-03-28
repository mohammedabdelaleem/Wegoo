using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateInitialImageNameForUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c",
                column: "ImageName",
                value: "user.png");
        }
    }
}
