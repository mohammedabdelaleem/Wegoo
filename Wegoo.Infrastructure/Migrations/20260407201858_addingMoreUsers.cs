using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addingMoreUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FullName", "ImageName", "IsDisabled", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1001", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user1@wegoo.com", true, "user 1", "user1.jpg", false, false, null, "USER1@WEGOO.COM", "USER1@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632201", false, "A92F1E67F4514B47B2A2C0D384C92A01", false, "user1@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1002", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user2@wegoo.com", true, "user 2", "user2.jpg", false, false, null, "USER2@WEGOO.COM", "USER2@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632202", false, "A92F1E67F4514B47B2A2C0D384C92A02", false, "user2@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1003", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user3@wegoo.com", true, "user 3", "user3.jpg", false, false, null, "USER3@WEGOO.COM", "USER3@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632203", false, "A92F1E67F4514B47B2A2C0D384C92A03", false, "user3@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1004", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user4@wegoo.com", true, "user 4", "user4.jpg", false, false, null, "USER4@WEGOO.COM", "USER4@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632204", false, "A92F1E67F4514B47B2A2C0D384C92A04", false, "user4@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1005", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user5@wegoo.com", true, "user 5", "user5.jpg", false, false, null, "USER5@WEGOO.COM", "USER5@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632205", false, "A92F1E67F4514B47B2A2C0D384C92A05", false, "user5@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1006", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user6@wegoo.com", true, "user 6", "user6.jpg", false, false, null, "USER6@WEGOO.COM", "USER6@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632206", false, "A92F1E67F4514B47B2A2C0D384C92A06", false, "user6@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1007", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user7@wegoo.com", true, "user 7", "user7.jpg", false, false, null, "USER7@WEGOO.COM", "USER7@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632207", false, "A92F1E67F4514B47B2A2C0D384C92A07", false, "user7@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1008", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user8@wegoo.com", true, "user 8", "user8.jpg", false, false, null, "USER8@WEGOO.COM", "USER8@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632208", false, "A92F1E67F4514B47B2A2C0D384C92A08", false, "user8@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1009", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user9@wegoo.com", true, "user 9", "user9.jpg", false, false, null, "USER9@WEGOO.COM", "USER9@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632209", false, "A92F1E67F4514B47B2A2C0D384C92A09", false, "user9@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1010", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user10@wegoo.com", true, "user 10", "user10.jpg", false, false, null, "USER10@WEGOO.COM", "USER10@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632210", false, "A92F1E67F4514B47B2A2C0D384C92A10", false, "user10@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1011", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user11@wegoo.com", true, "user 11", "user11.jpg", false, false, null, "USER11@WEGOO.COM", "USER11@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632211", false, "A92F1E67F4514B47B2A2C0D384C92A11", false, "user11@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1012", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user12@wegoo.com", true, "user 12", "user12.jpg", false, false, null, "USER12@WEGOO.COM", "USER12@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632212", false, "A92F1E67F4514B47B2A2C0D384C92A7D", false, "user12@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1013", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user13@wegoo.com", true, "user 13", "user13.jpg", false, false, null, "USER13@WEGOO.COM", "USER13@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632213", false, "A92F1E67F4514B47B2A2C0D384C92A13", false, "user13@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1014", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user14@wegoo.com", true, "user 14", "user14.jpg", false, false, null, "USER14@WEGOO.COM", "USER14@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632214", false, "A92F1E67F4514B47B2A2C0D384C92A14", false, "user14@wegoo.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1015", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user15@wegoo.com", true, "user 15", "user15.jpg", false, false, null, "USER15@WEGOO.COM", "USER15@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632215", false, "A92F1E67F4514B47B2A2C0D384C92A15", false, "user15@wegoo.com" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015");
        }
    }
}
