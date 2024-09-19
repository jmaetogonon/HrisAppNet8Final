using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrisAppNet8.Migrations
{
    /// <inheritdoc />
    public partial class MG091820241105 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RefPEmail3",
                table: "App_OtherInfosT",
                newName: "RefPosition3");

            migrationBuilder.RenameColumn(
                name: "RefAddress3",
                table: "App_OtherInfosT",
                newName: "RefEmail3");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RefPosition3",
                table: "App_OtherInfosT",
                newName: "RefPEmail3");

            migrationBuilder.RenameColumn(
                name: "RefEmail3",
                table: "App_OtherInfosT",
                newName: "RefAddress3");
        }
    }
}
