using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateFromHomeToWork : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1,
                column: "Content",
                value: "Today I finally started working on my social media application using ASP.NET\r\n        Core and JavaScript, and honestly it feels amazing to see everything coming together step by step after all the\r\n        planning and learning.🌍");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1,
                column: "Content",
                value: "Today I finally started working on my social media application using ASP.NET\n        Core and JavaScript, and honestly it feels amazing to see everything coming together step by step after all the\n        planning and learning.🌍");
        }
    }
}
