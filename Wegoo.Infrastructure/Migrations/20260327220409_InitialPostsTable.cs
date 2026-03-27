using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImgUrl",
                table: "Posts",
                newName: "ImgName");

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "Content", "CreatedBy", "CreatedDate", "ImgName", "IsDeleted", "IsPrivate", "NrOfReports", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[,]
                {
                    { 1, "Today I finally started working on my social media application using ASP.NET\n        Core and JavaScript, and honestly it feels amazing to see everything coming together step by step after all the\n        planning and learning.🌍", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "1.jpg", false, false, 0, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 2, "My journey in web development has been full of challenges, but every bug I fix and every feature I build makes me more confident and motivated to keep improving my skills.", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "2.jpg", false, false, 0, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 3, "I spent the whole day debugging an issue in Entity Framework Core, and even though it was frustrating at first, I learned a lot about how relationships and migrations actually work behind the scenes.", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "3.jpg", false, false, 0, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 4, "Nothing beats the feeling of writing clean code, organizing your project structure properly, and seeing your application run smoothly without errors after hours of hard work.", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 5, "Working on both frontend and backend at the same time is not easy, but it really helps me understand how everything connects together in a real-world application.", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 6, "Sometimes I feel overwhelmed by the amount of things I need to learn as a developer, but I remind myself that consistency and daily practice will eventually lead me to where I want to be.", "User1", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "4.jpg", false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 7, "Today I improved the UI of my application and added some animations, and it made a huge difference in how the app feels and how users might interact with it.", "User1", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "5.jpg", false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 8, "I really enjoy solving complex problems in programming because it pushes me to think differently and explore new approaches that I wouldn’t normally consider.", "User1", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "6.jpg", false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 9, "Building a full-stack application from scratch is one of the most challenging things I have done, but it is also one of the most rewarding experiences in my learning journey.", "User1", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 10, "I am trying to focus more on writing maintainable and scalable code instead of just making things work, because I know this will make a big difference in real projects.", "User1", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "7.jpg", false, false, 0, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.RenameColumn(
                name: "ImgName",
                table: "Posts",
                newName: "ImgUrl");
        }
    }
}
