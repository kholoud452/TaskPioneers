using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskBackend.Migrations
{
    /// <inheritdoc />
    public partial class adddropdownCol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DropdownValues",
                table: "EmployeeProperties",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DropdownValues",
                table: "EmployeeProperties");
        }
    }
}
