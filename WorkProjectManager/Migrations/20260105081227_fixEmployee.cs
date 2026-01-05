using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkProjectManager.Migrations
{
    /// <inheritdoc />
    public partial class fixEmployee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "tel",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tel",
                table: "Employees");
        }
    }
}
