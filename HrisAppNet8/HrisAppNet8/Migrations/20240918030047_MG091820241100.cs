using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrisAppNet8.Migrations
{
    /// <inheritdoc />
    public partial class MG091820241100 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "App_OtherInfosT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SpecialAchievement1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SpecialAchievementDate1 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SpecialAchievement2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SpecialAchievementDate2 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SpecialAchievement3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SpecialAchievementDate3 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Membership1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Membership2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Membership3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Skills1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Skills2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Language1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Language2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sports1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sports2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Hobbies1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Hobbies2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Talents1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Talents2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelativesName1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelativesName2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefName1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefCompany1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefPosition1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefEmail1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefNo1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefName2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefCompany2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefPosition2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefEmail2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefNo2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefName3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefCompany3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefPEmail3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefAddress3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefNo3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SD1 = table.Column<bool>(type: "bit", nullable: false),
                    SDDetail1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SD2 = table.Column<bool>(type: "bit", nullable: false),
                    SDDetail2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SD3 = table.Column<bool>(type: "bit", nullable: false),
                    SDDetail3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SD4 = table.Column<bool>(type: "bit", nullable: false),
                    SDDetail4 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SD5 = table.Column<bool>(type: "bit", nullable: false),
                    SDDetail5 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SD6 = table.Column<bool>(type: "bit", nullable: false),
                    SDDetail6 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SD7 = table.Column<bool>(type: "bit", nullable: false),
                    SDDetail7 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SD8 = table.Column<bool>(type: "bit", nullable: false),
                    SDDetail8 = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App_OtherInfosT", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "App_OtherInfosT");
        }
    }
}
