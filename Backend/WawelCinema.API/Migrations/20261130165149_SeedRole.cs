using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WawelCinema.Migrations
{
    /// <inheritdoc />
    public partial class SeedRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "0e8d0b00-b1c7-4667-9f8a-7a88d548e6e5", "08e4eea8-6a2b-4e31-819f-28066c4e07a1", "Admin", "ADMIN" },
                    { "fdbe7dbc-ee9d-4c7a-ae15-45dc74bf0367", "9745b755-a58b-4012-8e80-186809f71534", "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0e8d0b00-b1c7-4667-9f8a-7a88d548e6e5");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fdbe7dbc-ee9d-4c7a-ae15-45dc74bf0367");
        }
    }
}
