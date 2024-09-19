using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrisAppNet8.Migrations
{
    /// <inheritdoc />
    public partial class MG091820240310 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAuthorized",
                table: "App_OtherInfosT",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAuthorized",
                table: "App_OtherInfosT");
        }
    }
}
