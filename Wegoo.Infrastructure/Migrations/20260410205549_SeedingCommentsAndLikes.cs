using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedingCommentsAndLikes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "Content", "CreatedBy", "CreatedDate", "PostId", "UpdatedBy", "UpdatedDate", "UserId" },
                values: new object[,]
                {
                    { 6, "Nice post!", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { 7, "Great content 👌", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" },
                    { 8, "Very helpful!", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" },
                    { 9, "Keep going 🔥", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" },
                    { 10, "Loved this!", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" },
                    { 1017, "Amazing!", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005" },
                    { 1018, "So cool 😎", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006" },
                    { 1019, "Interesting idea", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007" },
                    { 1020, "Well explained", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008" },
                    { 1021, "Good job 👍", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009" },
                    { 1022, "Nice effort", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010" },
                    { 1023, "Very clear", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011" },
                    { 1024, "Helpful 👍", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012" },
                    { 1025, "Awesome!", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013" },
                    { 1026, "Keep it up", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014" },
                    { 1027, "Nice explanation", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015" },
                    { 1028, "Loved it ❤️", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016" },
                    { 1029, "Great!", "Admin", new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 1030, "This is really useful!", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" },
                    { 1031, "I like this idea", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" },
                    { 1032, "Very creative 👏", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" },
                    { 1033, "Nice details!", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" },
                    { 1034, "Thanks for sharing", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005" },
                    { 1035, "Helpful content 👍", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006" },
                    { 1036, "Well written", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007" },
                    { 1037, "Clear explanation", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008" },
                    { 1038, "Awesome post!", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009" },
                    { 1039, "Keep posting 🔥", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010" },
                    { 1041, "Very insightful", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1001, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011" },
                    { 1042, "Loved the explanation", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1001, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012" },
                    { 1043, "Brilliant 👌", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013" },
                    { 1044, "Nice structure", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014" },
                    { 1045, "Very informative", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015" },
                    { 1046, "Good explanation 👍", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016" },
                    { 1047, "Nice one!", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { 1048, "Keep improving 💪", "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, null, "01978f6e-267c-7c96-b179-d2e08d73f69b" }
                });

            migrationBuilder.InsertData(
                table: "Likes",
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1017);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1018);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1019);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1020);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1025);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1026);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1027);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1028);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1029);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1030);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1031);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1032);

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 1, "01978f6e-267c-7c96-b179-d2e08d73f69b" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 9, "01978f6e-267c-7c96-b179-d2e08d73f69b" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 1, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 10, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 1, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 2, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 1001, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 1, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 2, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 1001, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 2, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 3, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 1001, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 2, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 3, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 1001, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 3, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 4, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 3, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 4, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 4, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 5, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 4, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 5, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 5, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 6, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 5, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 6, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 6, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 7, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 6, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 7, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 7, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 8, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 7, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 8, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 8, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 9, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016" });

            migrationBuilder.DeleteData(
                table: "Likes",
                keyColumns: new[] { "PostId", "UserId" },
                keyValues: new object[] { 10, "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" });
        }
    }
}
