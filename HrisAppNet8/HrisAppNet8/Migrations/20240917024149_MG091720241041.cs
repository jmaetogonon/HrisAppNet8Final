using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrisAppNet8.Migrations
{
    /// <inheritdoc />
    public partial class MG091720241041 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Alter the 'PresentSalary' column to have the correct precision and scale
            migrationBuilder.AlterColumn<decimal>(
                name: "PresentSalary",
                table: "ApplicantT",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            // Alter the 'ExpectedSalary' column to have the correct precision and scale
            migrationBuilder.AlterColumn<decimal>(
                name: "ExpectedSalary",
                table: "ApplicantT",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revert the changes if the migration is rolled back
            migrationBuilder.AlterColumn<decimal>(
                name: "PresentSalary",
                table: "ApplicantT",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ExpectedSalary",
                table: "ApplicantT",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
