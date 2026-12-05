using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjectBaseNetCore10.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false),
                    IsProtected = table.Column<bool>(type: "boolean", nullable: false),
                    DBStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Name = table.Column<string>(type: "varchar(2560)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "varchar(2560)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "varchar(2560)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false),
                    Name = table.Column<string>(type: "varchar(256)", nullable: false),
                    Flag = table.Column<string>(type: "varchar(2560)", nullable: true),
                    Culture = table.Column<string>(type: "varchar(256)", nullable: true),
                    DBStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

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

            migrationBuilder.CreateTable(
                name: "SiteSettings",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false),
                    Name = table.Column<string>(type: "varchar(256)", nullable: false),
                    Email = table.Column<string>(type: "varchar(256)", nullable: true),
                    Phone = table.Column<string>(type: "varchar(256)", nullable: true),
                    Document = table.Column<string>(type: "varchar(256)", nullable: true),
                    Address = table.Column<string>(type: "text", nullable: true),
                    DBStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "varchar(36)", nullable: false),
                    ClaimType = table.Column<string>(type: "varchar(2560)", nullable: true),
                    ClaimValue = table.Column<string>(type: "varchar(2560)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false),
                    RoleId = table.Column<string>(type: "varchar(36)", nullable: true),
                    Name = table.Column<string>(type: "varchar(2560)", nullable: false),
                    Avatar = table.Column<string>(type: "varchar(256)", nullable: true),
                    Document = table.Column<string>(type: "varchar(20)", nullable: true),
                    LastLogin = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RefreshToken = table.Column<string>(type: "varchar(2560)", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DBStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsProtected = table.Column<bool>(type: "boolean", nullable: false),
                    CodeChangePassword = table.Column<string>(type: "varchar(2560)", nullable: true),
                    DateExpireCode = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    UserName = table.Column<string>(type: "varchar(2560)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "varchar(2560)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "varchar(2560)", maxLength: 256, nullable: false),
                    NormalizedEmail = table.Column<string>(type: "varchar(2560)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "varchar(2560)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "varchar(2560)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "varchar(2560)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "varchar(20)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Translations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(36)", nullable: false),
                    LanguageId = table.Column<string>(type: "varchar(36)", nullable: false),
                    KeyName = table.Column<string>(type: "varchar(256)", nullable: false),
                    Value = table.Column<string>(type: "varchar(256)", nullable: true),
                    Sector = table.Column<string>(type: "varchar(2560)", nullable: true),
                    DBStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Created = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Translations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "varchar(36)", nullable: false),
                    ClaimType = table.Column<string>(type: "varchar(2560)", nullable: true),
                    ClaimValue = table.Column<string>(type: "varchar(2560)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "varchar(2560)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "varchar(2560)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "varchar(2560)", nullable: true),
                    UserId = table.Column<string>(type: "varchar(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(36)", nullable: false),
                    RoleId = table.Column<string>(type: "varchar(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(36)", nullable: false),
                    LoginProvider = table.Column<string>(type: "varchar(2560)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "varchar(2560)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "varchar(2560)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Created", "IsProtected", "LastUpdated", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "97b37423-7c08-4720-b056-46938305637c", "f95c494d-6feb-4214-b00b-aab63e3625be", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, "Admin", "ADMIN" },
                    { "E24DC9E5-8861-4D3B-954F-29197DD555C3", "6e464957-7a7b-4f1b-81fa-398a44b0b7c2", new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), true, null, "SuperAdmin", "SUPERADMIN" }
                });

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Id", "Created", "Culture", "Flag", "LastUpdated", "Name" },
                values: new object[,]
                {
                    { "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "pt-BR", null, null, "Portuguese (Brazil)" },
                    { "51cd7a22-9fa3-4587-98b3-744a2b01e34f", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "en-US", null, null, "English" }
                });

            migrationBuilder.InsertData(
                table: "SiteSettings",
                columns: new[] { "Id", "Address", "Created", "Document", "Email", "LastUpdated", "Name", "Phone" },
                values: new object[] { "3a742ad7-3af2-4ac1-890a-cd9f727fc0bb", null, new DateTime(2026, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "Project Base", null });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 1, "Permission", "Menu_Settings", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 2, "Permission", "SubMenu_System", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 3, "Permission", "SubMenu_Administrators", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 4, "Permission", "SubMenu_Roles", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 5, "Permission", "SubMenu_Languages", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 6, "Permission", "List_Admin", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 7, "Permission", "Show_Admin", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 8, "Permission", "Create_Admin", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 9, "Permission", "Update_Admin", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 10, "Permission", "Delete_Admin", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 11, "Permission", "UpdateStatus_Admin", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 12, "Permission", "ResetPassword_Admin", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 13, "Permission", "List_Role", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 14, "Permission", "Show_Role", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 15, "Permission", "Create_Role", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 16, "Permission", "Update_Role", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 17, "Permission", "Delete_Role", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 18, "Permission", "List_Language", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 19, "Permission", "Show_Language", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 20, "Permission", "Create_Language", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 21, "Permission", "Update_Language", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 22, "Permission", "Delete_Language", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 23, "Permission", "UpdateStatus_Language", "E24DC9E5-8861-4D3B-954F-29197DD555C3" },
                    { 24, "Permission", "Update_Translation", "E24DC9E5-8861-4D3B-954F-29197DD555C3" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "CodeChangePassword", "ConcurrencyStamp", "Created", "DateExpireCode", "Document", "Email", "EmailConfirmed", "IsProtected", "LastLogin", "LastUpdated", "LockoutEnabled", "LockoutEnd", "Name", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RefreshToken", "RefreshTokenExpiryTime", "RoleId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "e57aa437-0ccc-4e41-8726-8993b4f82de6", 0, null, null, "d2cbb4d9-641a-4a00-87a1-4411daff8468", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "00000000000", "superadmin@demo.com", true, true, null, null, false, null, "Super Admin", "SUPERADMIN@DEMO.COM", "SUPERADMIN@DEMO.COM", "AQAAAAEAACcQAAAAELR/um+szgRJwOumNfaFaDSFtFLrq2EAip1laEHehvVuOspLwu7yTXvIAuHEvi0JhA==", null, true, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "E24DC9E5-8861-4D3B-954F-29197DD555C3", "a0302615-a1cf-4cf7-88a3-d7972edfc396", false, "superadmin@demo.com" });

            migrationBuilder.InsertData(
                table: "Translations",
                columns: new[] { "Id", "Created", "KeyName", "LanguageId", "LastUpdated", "Sector", "Value" },
                values: new object[,]
                {
                    { "0320b2b4-cd6a-43ec-b668-2e7bc3bc3f96", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_system", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Sistema" },
                    { "17da64f6-b7f5-4e5c-a1e5-88066fdc1d46", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_system", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "System" },
                    { "66d8e636-7bbe-451a-aa2e-0250a2d635b6", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_roles", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "Roles" },
                    { "6f19fceb-5790-4b60-a1d3-010d84b05fb9", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_administrators", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Administradores" },
                    { "972961cd-5c09-41a6-998e-fe21f1346448", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_languages", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Idiomas" },
                    { "a69eca13-83f6-4c27-bc90-c425610f9127", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_languages", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "Languages" },
                    { "f5270b54-6158-41de-a489-43a02c96c32c", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_roles", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "SubMenu", "Papeis" },
                    { "f85d0715-9adc-488d-a7b0-e02729d51e67", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "Menu", "Settings" },
                    { "fed13e2d-0e46-4795-9afa-c66100859ac7", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_administrators", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "SubMenu", "Administrators" },
                    { "ffb64a75-a046-4827-b185-5e9f714b363b", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "Menu", "Configurações" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "E24DC9E5-8861-4D3B-954F-29197DD555C3", "e57aa437-0ccc-4e41-8726-8993b4f82de6" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_RoleId",
                table: "AspNetUsers",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Translations_LanguageId",
                table: "Translations",
                column: "LanguageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Shortcuts");

            migrationBuilder.DropTable(
                name: "SiteSettings");

            migrationBuilder.DropTable(
                name: "Translations");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "AspNetRoles");
        }
    }
}
