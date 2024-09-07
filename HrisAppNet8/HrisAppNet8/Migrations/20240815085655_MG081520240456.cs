using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrisAppNet8.Migrations
{
    /// <inheritdoc />
    public partial class MG081520240456 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MyId",
                table: "SectionT");

            migrationBuilder.DropColumn(
                name: "MyId",
                table: "DivisionT");

            migrationBuilder.DropColumn(
                name: "MyId",
                table: "DepartmentT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MyId",
                table: "SectionT",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MyId",
                table: "DivisionT",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MyId",
                table: "DepartmentT",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
