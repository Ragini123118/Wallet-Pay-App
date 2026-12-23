using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WalletAuthApi.Migrations
{
    /// <inheritdoc />
    public partial class RoleMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "57976aef-ff04-4a4c-8702-9100faf02306", "account-manager-stamp-2024", "AccountManager", "ACCOUNTMANAGER" },
                    { "a3729e37-97c4-4e7f-ab6c-f7d7a25f5080", "project-admin-stamp-2024", "ProjectAdmin", "PROJECTADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "57976aef-ff04-4a4c-8702-9100faf02306");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a3729e37-97c4-4e7f-ab6c-f7d7a25f5080");
        }
    }
}
