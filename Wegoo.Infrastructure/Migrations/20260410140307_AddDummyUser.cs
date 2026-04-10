using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Wegoo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDummyUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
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
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FullName", "ImageName", "IsDisabled", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd1016", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "dummy@wegoo.com", true, "dummy user", "profile.jpg", false, false, null, "DUMMY@WEGOO.COM", "DUMMY@WEGOO.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632216", false, "A92F1E67F4514B47B2A2C0D384C92A16", false, "dummy@wegoo.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a001" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a002" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a003" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a004" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a005" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a006" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a007" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a008" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a009" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a010" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a011" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a012" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a013" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a014" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a015" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016" });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016");
        }
    }
}
