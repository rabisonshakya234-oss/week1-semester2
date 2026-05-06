using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace week1.Migrations
{
    /// <inheritdoc />
    public partial class RolesSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "5618511f-4cc0-4db5-a936-1c37835c1d4f", "", "Admin", "ADMIN" },
                    { "67fe5857-36f2-421e-b604-defc258b34f5", "", "Student", "STUDENT" },
                    { "8e6cce0c-063e-4145-88c2-8be5512c08d5", "", "Instructor", "INSTRUCTOR" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "5618511f-4cc0-4db5-a936-1c37835c1d4f");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "67fe5857-36f2-421e-b604-defc258b34f5");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "8e6cce0c-063e-4145-88c2-8be5512c08d5");
        }
    }
}
