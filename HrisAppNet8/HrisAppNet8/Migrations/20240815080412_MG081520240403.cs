using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrisAppNet8.Migrations
{
    /// <inheritdoc />
    public partial class MG081520240403 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "DivisionId",
                table: "DepartmentT",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentT_DivisionId",
                table: "DepartmentT",
                column: "DivisionId");

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentT_DivisionT_DivisionId",
                table: "DepartmentT",
                column: "DivisionId",
                principalTable: "DivisionT",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentT_DivisionT_DivisionId",
                table: "DepartmentT");

            migrationBuilder.DropIndex(
                name: "IX_DepartmentT_DivisionId",
                table: "DepartmentT");

            migrationBuilder.AlterColumn<int>(
                name: "DivisionId",
                table: "DepartmentT",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
