using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectBaseNetCore10.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class TbNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false),
                    UserId = table.Column<string>(type: "varchar(36)", nullable: true),
                    Title = table.Column<string>(type: "varchar(256)", nullable: false),
                    Message = table.Column<string>(type: "varchar(256)", nullable: false),
                    Type = table.Column<string>(type: "varchar(256)", nullable: false),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    DBStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "97b37423-7c08-4720-b056-46938305637c",
                column: "ConcurrencyStamp",
                value: "e66931ea-5ee4-4ba2-96fa-30a0591fd3eb");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "E24DC9E5-8861-4D3B-954F-29197DD555C3",
                column: "ConcurrencyStamp",
                value: "c16fdb89-0906-4f03-b241-01cc9f1f63c4");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "e57aa437-0ccc-4e41-8726-8993b4f82de6",
                columns: new[] { "ConcurrencyStamp", "NormalizedUserName", "SecurityStamp", "UserName" },
                values: new object[] { "299dc9ab-8171-47ac-b2d4-abb8b16761ee", "SUPERADMIN@DEMO.COM", "67a850cd-23c1-480f-813c-dc18de1598ae", "superadmin@demo.com" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "97b37423-7c08-4720-b056-46938305637c",
                column: "ConcurrencyStamp",
                value: "a3c7efe0-4ef1-4450-afb5-d9e2fe62c50c");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "E24DC9E5-8861-4D3B-954F-29197DD555C3",
                column: "ConcurrencyStamp",
                value: "5a16c5d2-4825-4a41-ac6d-8013a5fc079f");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "e57aa437-0ccc-4e41-8726-8993b4f82de6",
                columns: new[] { "ConcurrencyStamp", "NormalizedUserName", "SecurityStamp", "UserName" },
                values: new object[] { "17f53ce0-2670-431a-8502-f3993a192be4", "SUPERADMIN", "15dc1a10-9e0f-4b30-8d86-014e54668184", "superadmin" });
        }
    }
}
