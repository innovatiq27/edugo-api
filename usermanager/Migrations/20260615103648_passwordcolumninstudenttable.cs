using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace usermanager.Migrations
{
    /// <inheritdoc />
    public partial class passwordcolumninstudenttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Passwords",
                table: "students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Passwords",
                table: "students");
        }
    }
}
