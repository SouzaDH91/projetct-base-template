using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjectBaseNetCore10.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class TbRolesAddFieldIsProtected : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "0987c503-3a3b-4c4b-9af0-1f10b3326b4f");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "335b701e-5ba3-414c-ba14-1efcaf706cdf");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "50c121db-4d76-4296-83cf-eaa94f159beb");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "5e3010c9-3082-4fa6-904c-b490127efe92");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "8548eadb-1934-468d-962c-867747015125");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "968b9401-6ed5-4e19-8306-010ffa91fd8d");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "a667b756-293a-4600-8d49-6c31173d25bd");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "be2ed493-d870-4c0a-ab94-1c4330a86c1e");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "cc2c3e83-f365-4fa7-b383-1b9c02ecb5a1");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "e0339766-2e67-4314-a932-dc122367aebf");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "97b37423-7c08-4720-b056-46938305637c",
                column: "ConcurrencyStamp",
                value: "aa96878e-9f42-419d-8fc9-165aecf0ceac");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "E24DC9E5-8861-4D3B-954F-29197DD555C3",
                column: "ConcurrencyStamp",
                value: "4e09310e-ca1c-4b74-8a88-c6a24849d471");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "e57aa437-0ccc-4e41-8726-8993b4f82de6",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "3a570914-9d18-40eb-ada8-e4bc4d8a3be1", "29ebcc6b-8c15-4bef-bdaa-e2d5990c71b0" });

            migrationBuilder.InsertData(
                table: "Translations",
                columns: new[] { "Id", "Created", "KeyName", "LanguageId", "LastUpdated", "Sector", "Value" },
                values: new object[,]
                {
                    { "0bc441af-4b24-42f1-9b9b-c666527c43e4", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_system", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Sistema" },
                    { "2843c0b2-ddb5-4ea5-aab0-29b3b2d4d806", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_roles", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "Roles" },
                    { "2b977c62-0cd0-4cb9-b18c-00eaa9f0b46c", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "Menu", "Settings" },
                    { "3a8f3c40-ebce-46f3-80d4-d990bd1f2fa3", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_roles", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Papeis" },
                    { "5faee897-c917-496f-b128-8813c61dd4ef", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_administrators", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "Administrators" },
                    { "74908229-1148-4484-a756-39e1fbcb5f03", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_languages", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "Languages" },
                    { "ad180ae0-d65e-4406-b3af-54e0812675c0", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_system", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "System" },
                    { "d164d84f-919c-4b87-a9a0-2e8ed45b1569", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_administrators", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Administradores" },
                    { "d80e4bdc-a669-4bde-ad11-a4b8ae1fe367", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_languages", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Idiomas" },
                    { "e78dfcf8-e909-4543-adc0-2c82e4331a51", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "Menu", "Configurações" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "0bc441af-4b24-42f1-9b9b-c666527c43e4");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "2843c0b2-ddb5-4ea5-aab0-29b3b2d4d806");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "2b977c62-0cd0-4cb9-b18c-00eaa9f0b46c");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "3a8f3c40-ebce-46f3-80d4-d990bd1f2fa3");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "5faee897-c917-496f-b128-8813c61dd4ef");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "74908229-1148-4484-a756-39e1fbcb5f03");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "ad180ae0-d65e-4406-b3af-54e0812675c0");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "d164d84f-919c-4b87-a9a0-2e8ed45b1569");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "d80e4bdc-a669-4bde-ad11-a4b8ae1fe367");

            migrationBuilder.DeleteData(
                table: "Translations",
                keyColumn: "Id",
                keyValue: "e78dfcf8-e909-4543-adc0-2c82e4331a51");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "97b37423-7c08-4720-b056-46938305637c",
                column: "ConcurrencyStamp",
                value: "c2c9a3b7-9557-47c6-94a7-d52cb1cb8aa4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "E24DC9E5-8861-4D3B-954F-29197DD555C3",
                column: "ConcurrencyStamp",
                value: "07630832-77c6-48b2-a750-eea915bed060");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "e57aa437-0ccc-4e41-8726-8993b4f82de6",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "71fda6ee-812a-4f27-ae72-1770a01d849e", "b4750a98-a5a6-417d-a66b-89e9591afdef" });

            migrationBuilder.InsertData(
                table: "Translations",
                columns: new[] { "Id", "Created", "KeyName", "LanguageId", "LastUpdated", "Sector", "Value" },
                values: new object[,]
                {
                    { "0987c503-3a3b-4c4b-9af0-1f10b3326b4f", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_roles", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "Roles" },
                    { "335b701e-5ba3-414c-ba14-1efcaf706cdf", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_administrators", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "Administrators" },
                    { "50c121db-4d76-4296-83cf-eaa94f159beb", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "Menu", "Configurações" },
                    { "5e3010c9-3082-4fa6-904c-b490127efe92", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_roles", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Papeis" },
                    { "8548eadb-1934-468d-962c-867747015125", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_system", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Sistema" },
                    { "968b9401-6ed5-4e19-8306-010ffa91fd8d", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_languages", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "Languages" },
                    { "a667b756-293a-4600-8d49-6c31173d25bd", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_languages", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Idiomas" },
                    { "be2ed493-d870-4c0a-ab94-1c4330a86c1e", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_administrators", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Administradores" },
                    { "cc2c3e83-f365-4fa7-b383-1b9c02ecb5a1", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "Menu", "Settings" },
                    { "e0339766-2e67-4314-a932-dc122367aebf", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_system", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "System" }
                });
        }
    }
}
