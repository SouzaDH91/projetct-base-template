using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectBaseNetCore10.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class TbShortcuts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Shortcuts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false),
                    Title = table.Column<string>(type: "varchar(256)", nullable: false),
                    Icon = table.Column<string>(type: "varchar(256)", nullable: false),
                    Link = table.Column<string>(type: "varchar(256)", nullable: false),
                    DBStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shortcuts", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "97b37423-7c08-4720-b056-46938305637c",
                column: "ConcurrencyStamp",
                value: "7a764309-eab6-4868-a32c-c952e1ccb062");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "E24DC9E5-8861-4D3B-954F-29197DD555C3",
                column: "ConcurrencyStamp",
                value: "8a429710-f6a2-4e67-80c6-d58ebf45e920");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "e57aa437-0ccc-4e41-8726-8993b4f82de6",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "d63c9362-7337-454a-8a93-ff409761e61c", "b85fce47-bf18-4302-8166-8c3bc2d18826" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Shortcuts");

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
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "299dc9ab-8171-47ac-b2d4-abb8b16761ee", "67a850cd-23c1-480f-813c-dc18de1598ae" });
        }
    }
}
