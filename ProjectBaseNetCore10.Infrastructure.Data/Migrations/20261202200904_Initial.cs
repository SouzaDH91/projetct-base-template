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
                columns: new[] { "Id", "ConcurrencyStamp", "Created", "LastUpdated", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "97b37423-7c08-4720-b056-46938305637c", "2593ca96-025a-49de-96b3-c8b35e57d404", new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Admin", "ADMIN" },
                    { "E24DC9E5-8861-4D3B-954F-29197DD555C3", "f0045300-193c-4221-9b01-9488926a8906", new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "SuperAdmin", "SUPERADMIN" }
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
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "CodeChangePassword", "ConcurrencyStamp", "Created", "DateExpireCode", "Document", "Email", "EmailConfirmed", "IsProtected", "LastLogin", "LastUpdated", "LockoutEnabled", "LockoutEnd", "Name", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RefreshToken", "RefreshTokenExpiryTime", "RoleId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "e57aa437-0ccc-4e41-8726-8993b4f82de6", 0, null, null, "8a9539b8-7e5e-4a22-91ee-90b8338d19df", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "00000000000", "superadmin@demo.com", true, true, null, null, false, null, "Super Admin", "SUPERADMIN@DEMO.COM", "SUPERADMIN@DEMO.COM", "AQAAAAEAACcQAAAAELR/um+szgRJwOumNfaFaDSFtFLrq2EAip1laEHehvVuOspLwu7yTXvIAuHEvi0JhA==", null, true, null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "E24DC9E5-8861-4D3B-954F-29197DD555C3", "8686ec53-b33e-4252-bb10-afe459b2d40e", false, "superadmin@demo.com" });

            migrationBuilder.InsertData(
                table: "Translations",
                columns: new[] { "Id", "Created", "KeyName", "LanguageId", "LastUpdated", "Value" },
                values: new object[,]
                {
                    { "15a1403b-ae8c-436d-bf67-90ec876b7d90", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_languages", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "Languages" },
                    { "2cf3585a-774e-4094-b61c-286239d8fc72", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "Configurações" },
                    { "629a977d-50f5-44c4-83f8-98198a5d2ae6", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_system", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "System" },
                    { "a3e978bf-3e42-41a0-a3a9-9c2a433122a2", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_administrators", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "Administradores" },
                    { "ad918f03-9fbf-43d3-bad7-fe217d6ce4cd", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_roles", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "Roles" },
                    { "bdf11c09-fcab-4fd2-8381-74b0cffaf88a", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_system", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "Sistema" },
                    { "e7d778a4-f1fc-408c-a646-5908a688185b", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_languages", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "Idiomas" },
                    { "f71a9385-bf0b-4f77-89e4-4a8a4ed5ad59", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "Settings" },
                    { "f866e54f-b06a-4fc9-9868-03ffdd0332b6", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_roles", "4ac40f26-03a6-4f8e-9cd0-bc7e7673d9ba", null, "Papeis" },
                    { "fbfa6b7f-f118-4e58-b682-61c6059c0559", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "menu_settings_submenu_administrators", "51cd7a22-9fa3-4587-98b3-744a2b01e34f", null, "Administrators" }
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
