using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrisAppNet8.Migrations
{
    /// <inheritdoc />
    public partial class Initial09132024 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccessoryRemarksT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccAssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessoryRemarksT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AreaT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AreaT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetCategoryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ACat_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ACat_Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetCategoryT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetLicenseRemarksT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LicenseAssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetLicenseRemarksT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetStatusT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetStatusT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetTypesT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AType_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AType_Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetTypesT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BioIPModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IP_Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Port = table.Column<int>(type: "int", nullable: false),
                    Device_Info = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Machine = table.Column<int>(type: "int", nullable: false),
                    Machine_Reg = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Is_AM = table.Column<bool>(type: "bit", nullable: false),
                    Is_PM = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Res_Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BioIPModel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BioModelArchiveT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineNumber = table.Column<int>(type: "int", nullable: false),
                    IndRegID = table.Column<int>(type: "int", nullable: false),
                    DateTimeRecord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOnlyRecord = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeOnlyRecord = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AttendanceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IPAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BioModelArchiveT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BioModelT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineNumber = table.Column<int>(type: "int", nullable: false),
                    IndRegID = table.Column<int>(type: "int", nullable: false),
                    DateTimeRecord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOnlyRecord = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeOnlyRecord = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AttendanceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IPAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BioModelT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CashBondT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashBondT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CivilStatusT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CivilStatusT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsumableRemarksT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConsumableCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumableRemarksT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DivisionT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DivisionT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmerRelationshipT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmerRelationshipT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_AddressT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentAdd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentBrgy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentCity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentProvince = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentZipCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PermanentCountry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PermanentAdd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PermanentBrgy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PermanentCity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PermanentProvince = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PermanentZipCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentCountry = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_AddressT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_CollegeT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CollSchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CollSchoolLoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CollAward = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CollSchoolYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CollCourse = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_CollegeT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_DoctorateT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocSchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocSchoolLoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocAward = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocSchoolYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocCourse = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_DoctorateT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_EmploymentDateT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpmentStatusId = table.Column<int>(type: "int", nullable: false),
                    ProbationStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProbationEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CasualStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CasualEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RegularizationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResignationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FixedStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FixedEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProjStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProjEndDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_EmploymentDateT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_EvaluationT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Eval1Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Eval2Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Eval3Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Eval5Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EvalStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateHired = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEvaluate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimesEvaluate = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_EvaluationT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_LicenseT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Examination = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LicenseNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rating = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_LicenseT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_MasteralT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MasSchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MasSchoolLoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MasAward = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MasSchoolYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MasCourse = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_MasteralT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_OtherEducT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OthersSchoolType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OthersSchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OthersSchoolLoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OthersAward = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OthersSchoolYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OthersCourse = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_OtherEducT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_PrimaryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PriSchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PriSchoolLoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PriAward = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PriSchoolYear = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_PrimaryT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_ProfBackgroundT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BasicSalary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RSLeaving = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_ProfBackgroundT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_SecondaryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecSchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecSchoolLoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecAward = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecSchoolYear = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_SecondaryT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_SeniorHST",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShsSchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShsSchoolLoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShsAward = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShsSchoolYear = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_SeniorHST", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_TrainingT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainingName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SponsorSpeaker = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrainingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_TrainingT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Emp_UndergraduateT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UGSchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UGSchoolLoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UGAward = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UGSchoolYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UGCourse = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_UndergraduateT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmploymentStatusT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmploymentStatusT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExtractLogsModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeUserId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Is_Start = table.Column<bool>(type: "bit", nullable: false),
                    Date_Start = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Date_Stop = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Date_Create = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date_Extract = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Is_Active = table.Column<bool>(type: "bit", nullable: false),
                    BioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtractLogsModel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExtractLogsModelArchive",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeUserId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Is_Start = table.Column<bool>(type: "bit", nullable: false),
                    Date_Start = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Date_Stop = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Date_Create = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date_Extract = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Is_Active = table.Column<bool>(type: "bit", nullable: false),
                    BioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtractLogsModelArchive", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GenderT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenderT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InactiveStatusT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InactiveStatusT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeaveTypesT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Unit = table.Column<double>(type: "float", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveTypesT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MainRemarksT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MainAssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainRemarksT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PositionComAppT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PosCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ComName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PositionComAppT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PositionEducT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PosCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EducName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PositionEducT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PositionKnowledgeT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PosCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KnowName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PositionKnowledgeT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PositionTechSkillT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PosCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SkillName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PositionTechSkillT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PositionWorkExpT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PosCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PositionWorkExpT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PosMPExternalT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    External_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    External_VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PosMPExternalT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RateTypeT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateTypeT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RestDayT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RestDayT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ScheduleTypeT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TimeIn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TimeOut = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleTypeT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShiftTimetableT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Timetable_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OnDuty_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OffDuty_Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Begin_C_In = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ending_C_In = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Begin_C_Out = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ending_C_Out = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Workday_Count = table.Column<int>(type: "int", nullable: false),
                    Minute_Count = table.Column<int>(type: "int", nullable: false),
                    Late_Time = table.Column<int>(type: "int", nullable: false),
                    LeaveEarly_Time = table.Column<int>(type: "int", nullable: false),
                    Must_C_In = table.Column<bool>(type: "bit", nullable: false),
                    Must_C_Out = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftTimetableT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatusT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UOMT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UOMT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserRoleT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoleT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VendorT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VendorT", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetSubCategoryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ASubCat_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ASubCat_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetSubCategoryT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetSubCategoryT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DepartmentT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DepartmentT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DepartmentT_DivisionT_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "DivisionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Emp_PayrollT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RateTypeId = table.Column<int>(type: "int", nullable: false),
                    Salary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CashbondId = table.Column<int>(type: "int", nullable: false),
                    MealAllowance = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BiometricID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BankAcc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TINNum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SSSNum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhilHealthNum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HDMFNum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RestDayId = table.Column<int>(type: "int", nullable: false),
                    ScheduleTypeId = table.Column<int>(type: "int", nullable: false),
                    Paytype = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_PayrollT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Emp_PayrollT_CashBondT_CashbondId",
                        column: x => x.CashbondId,
                        principalTable: "CashBondT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Emp_PayrollT_RateTypeT_RateTypeId",
                        column: x => x.RateTypeId,
                        principalTable: "RateTypeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Emp_PayrollT_RestDayT_RestDayId",
                        column: x => x.RestDayId,
                        principalTable: "RestDayT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Emp_PayrollT_ScheduleTypeT_ScheduleTypeId",
                        column: x => x.ScheduleTypeId,
                        principalTable: "ScheduleTypeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AnnouncementT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ann_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ann_Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ann_Desc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    DateStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnouncementT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnnouncementT_StatusT_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccessImgLogT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImgVerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Contenttype = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    Img_Data = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Img_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JM_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FolderTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FolderTitleVerId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessImgLogT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccessImgLogT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccessImgLogT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssetAccessImageT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Contenttype = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    Img_Data = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Img_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JM_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetAccessImageT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetAccessImageT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetAccessImageT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssetImageT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Contenttype = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    Img_Data = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Img_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JM_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetImageT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetImageT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetImageT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssetSubCategory2T",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ASubCat2_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ASubCat2_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetSubCategory2T", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetSubCategory2T_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetSubCategory2T_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssLicenseImageT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Contenttype = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    Img_Data = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Img_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JM_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssLicenseImageT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssLicenseImageT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssLicenseImageT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsumableImageT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Contenttype = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    Img_Data = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Img_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JM_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumableImageT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumableImageT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumableImageT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MainAssetImgLogT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImgVerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Contenttype = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    Img_Data = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Img_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JM_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FolderTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FolderTitleVerId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainAssetImgLogT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainAssetImgLogT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MainAssetImgLogT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DocumentT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Contenttype = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    Img_Data = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Img_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentT_DepartmentT_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "DepartmentT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DocumentT_DivisionT_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "DivisionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmpPictureT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Filename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_Contenttype = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Img_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    Img_Data = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Img_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpPictureT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmpPictureT_DepartmentT_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "DepartmentT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmpPictureT_DivisionT_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "DivisionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PositionT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PosCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    JobSummary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PosEducation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkExperience = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OtherCompetencies = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Restrictions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PositionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TemporaryDuration = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manpower = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PosMPExternalId = table.Column<int>(type: "int", nullable: false),
                    Supervisory = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PositionT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PositionT_AreaT_AreaId",
                        column: x => x.AreaId,
                        principalTable: "AreaT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PositionT_DepartmentT_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "DepartmentT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PositionT_DivisionT_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "DivisionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SectionT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SectionT_DepartmentT_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "DepartmentT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SectionT_DivisionT_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "DivisionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SubPositionT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubPosCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Emp_VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActiveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VacantDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    DateInactive = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PositionId = table.Column<int>(type: "int", nullable: false),
                    ReportingToId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubPositionT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubPositionT_AreaT_AreaId",
                        column: x => x.AreaId,
                        principalTable: "AreaT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubPositionT_DepartmentT_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "DepartmentT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubPositionT_DivisionT_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "DivisionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubPositionT_PositionT_PositionId",
                        column: x => x.PositionId,
                        principalTable: "PositionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Emp_PosHistoryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    NewAreaId = table.Column<int>(type: "int", nullable: false),
                    NewDivisionId = table.Column<int>(type: "int", nullable: false),
                    NewDepartmentId = table.Column<int>(type: "int", nullable: false),
                    NewSectionId = table.Column<int>(type: "int", nullable: false),
                    NewPositionId = table.Column<int>(type: "int", nullable: false),
                    DateStarted = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateEnded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmploymentStatusId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_PosHistoryT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Emp_PosHistoryT_AreaT_NewAreaId",
                        column: x => x.NewAreaId,
                        principalTable: "AreaT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Emp_PosHistoryT_DepartmentT_NewDepartmentId",
                        column: x => x.NewDepartmentId,
                        principalTable: "DepartmentT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Emp_PosHistoryT_EmploymentStatusT_EmploymentStatusId",
                        column: x => x.EmploymentStatusId,
                        principalTable: "EmploymentStatusT",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Emp_PosHistoryT_SubPositionT_NewPositionId",
                        column: x => x.NewPositionId,
                        principalTable: "SubPositionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Verify_Id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Extension = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Height = table.Column<int>(type: "int", nullable: true),
                    Weight = table.Column<int>(type: "int", nullable: true),
                    Birthdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GenderId = table.Column<int>(type: "int", nullable: false),
                    CivilStatusId = table.Column<int>(type: "int", nullable: false),
                    Religion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmerRelationshipId = table.Column<int>(type: "int", nullable: false),
                    EmerAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmerMobNum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateHired = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateInactiveStatus = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmploymentStatusId = table.Column<int>(type: "int", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    SubPositionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeT_AreaT_AreaId",
                        column: x => x.AreaId,
                        principalTable: "AreaT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeT_CivilStatusT_CivilStatusId",
                        column: x => x.CivilStatusId,
                        principalTable: "CivilStatusT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeT_DepartmentT_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "DepartmentT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeT_DivisionT_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "DivisionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeT_EmerRelationshipT_EmerRelationshipId",
                        column: x => x.EmerRelationshipId,
                        principalTable: "EmerRelationshipT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeT_EmploymentStatusT_EmploymentStatusId",
                        column: x => x.EmploymentStatusId,
                        principalTable: "EmploymentStatusT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeT_GenderT_GenderId",
                        column: x => x.GenderId,
                        principalTable: "GenderT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeT_StatusT_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeT_SubPositionT_SubPositionId",
                        column: x => x.SubPositionId,
                        principalTable: "SubPositionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssetMasterT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JMCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategory2Id = table.Column<int>(type: "int", nullable: true),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Serial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeviceID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Processor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RAM = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Storage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StorageType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MacAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PurchaseAmount = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EUF = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: true),
                    AssignedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedDateReleased = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedDateToReturn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssetStatusId = table.Column<int>(type: "int", nullable: false),
                    InUseStatusDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssetNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Asset = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UsernameAdmin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordAdmin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientIP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastCheckDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetMasterT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetMasterT_AreaT_AreaId",
                        column: x => x.AreaId,
                        principalTable: "AreaT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetMasterT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetMasterT_AssetStatusT_AssetStatusId",
                        column: x => x.AssetStatusId,
                        principalTable: "AssetStatusT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetMasterT_AssetSubCategory2T_SubCategory2Id",
                        column: x => x.SubCategory2Id,
                        principalTable: "AssetSubCategory2T",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetMasterT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetMasterT_AssetTypesT_TypeId",
                        column: x => x.TypeId,
                        principalTable: "AssetTypesT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetMasterT_EmployeeT_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetMasterT_EmployeeT_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AuditLogsArchiveT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeUserId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Module = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogsArchiveT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogsArchiveT_EmployeeT_EmployeeUserId",
                        column: x => x.EmployeeUserId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuditlogsT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeUserId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Module = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditlogsT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditlogsT_EmployeeT_EmployeeUserId",
                        column: x => x.EmployeeUserId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsumablesT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JMCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategory2Id = table.Column<int>(type: "int", nullable: true),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    Cons_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cons_Desc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UOMId = table.Column<int>(type: "int", nullable: true),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PricePerUOM = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    TotalPurchaseAmount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumablesT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumablesT_AreaT_AreaId",
                        column: x => x.AreaId,
                        principalTable: "AreaT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumablesT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumablesT_AssetSubCategory2T_SubCategory2Id",
                        column: x => x.SubCategory2Id,
                        principalTable: "AssetSubCategory2T",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConsumablesT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumablesT_AssetTypesT_TypeId",
                        column: x => x.TypeId,
                        principalTable: "AssetTypesT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumablesT_EmployeeT_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumablesT_UOMT_UOMId",
                        column: x => x.UOMId,
                        principalTable: "UOMT",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Emp_LeaveCreditT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EL = table.Column<int>(type: "int", nullable: false),
                    ML = table.Column<int>(type: "int", nullable: false),
                    PL = table.Column<int>(type: "int", nullable: false),
                    SL = table.Column<int>(type: "int", nullable: false),
                    VL = table.Column<int>(type: "int", nullable: false),
                    OL = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_LeaveCreditT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Emp_LeaveCreditT_EmployeeT_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Emp_LeaveHistoryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    From = table.Column<DateTime>(type: "datetime2", nullable: false),
                    To = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoOfDays = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsertedTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReadStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    LeaveTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_LeaveHistoryT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Emp_LeaveHistoryT_EmployeeT_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Emp_LeaveHistoryT_LeaveTypesT_LeaveTypeId",
                        column: x => x.LeaveTypeId,
                        principalTable: "LeaveTypesT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Emp_RateHistoryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Rate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateStarted = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateEnded = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EffectivityDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EffEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PositionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emp_RateHistoryT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Emp_RateHistoryT_EmployeeT_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Emp_RateHistoryT_SubPositionT_PositionId",
                        column: x => x.PositionId,
                        principalTable: "SubPositionT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserMasterT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Emp_VerifyId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    LoginStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReferralCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsUsernameUpdated = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserMasterT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserMasterT_EmployeeT_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssetAccessoryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JMCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategory2Id = table.Column<int>(type: "int", nullable: true),
                    AssetStatusId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Serial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PurchaseAmount = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InUseStatusDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EUF = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastCheckDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MainAssetId = table.Column<int>(type: "int", nullable: true),
                    MainAssetDateUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetAccessoryT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetAccessoryT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetAccessoryT_AssetMasterT_MainAssetId",
                        column: x => x.MainAssetId,
                        principalTable: "AssetMasterT",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetAccessoryT_AssetStatusT_AssetStatusId",
                        column: x => x.AssetStatusId,
                        principalTable: "AssetStatusT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetAccessoryT_AssetSubCategory2T_SubCategory2Id",
                        column: x => x.SubCategory2Id,
                        principalTable: "AssetSubCategory2T",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetAccessoryT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetAccessoryT_AssetTypesT_TypeId",
                        column: x => x.TypeId,
                        principalTable: "AssetTypesT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetAccessoryT_EmployeeT_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssetLastCheckT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MainAssetId = table.Column<int>(type: "int", nullable: true),
                    LastCheckDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetLastCheckT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetLastCheckT_AssetMasterT_MainAssetId",
                        column: x => x.MainAssetId,
                        principalTable: "AssetMasterT",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AssetLicenseT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JMCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategory2Id = table.Column<int>(type: "int", nullable: true),
                    AssetStatusId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Serial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PurchaseAmount = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InUseStatusDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EUF = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastCheckDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MainAssetId = table.Column<int>(type: "int", nullable: true),
                    MainAssetDateUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetLicenseT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetLicenseT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetLicenseT_AssetMasterT_MainAssetId",
                        column: x => x.MainAssetId,
                        principalTable: "AssetMasterT",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetLicenseT_AssetStatusT_AssetStatusId",
                        column: x => x.AssetStatusId,
                        principalTable: "AssetStatusT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetLicenseT_AssetSubCategory2T_SubCategory2Id",
                        column: x => x.SubCategory2Id,
                        principalTable: "AssetSubCategory2T",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssetLicenseT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetLicenseT_AssetTypesT_TypeId",
                        column: x => x.TypeId,
                        principalTable: "AssetTypesT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetLicenseT_EmployeeT_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssetMasterHistoryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MainAssetId = table.Column<int>(type: "int", nullable: false),
                    MainAssetCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    AssignedDateReleased = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedDateToReturn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetMasterHistoryT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetMasterHistoryT_AssetMasterT_MainAssetId",
                        column: x => x.MainAssetId,
                        principalTable: "AssetMasterT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetMasterHistoryT_EmployeeT_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cons_TransactionT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Transact_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Transact_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConsumableId = table.Column<int>(type: "int", nullable: false),
                    ConsumableCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    Transact_Qty = table.Column<int>(type: "int", nullable: false),
                    Total_Qty = table.Column<int>(type: "int", nullable: false),
                    PurchasedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PurchaseAmount = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    PricePerUOM = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    InvoiceNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VendorId = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedById = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cons_TransactionT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cons_TransactionT_ConsumablesT_ConsumableId",
                        column: x => x.ConsumableId,
                        principalTable: "ConsumablesT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cons_TransactionT_DepartmentT_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "DepartmentT",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Cons_TransactionT_EmployeeT_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "EmployeeT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cons_TransactionT_EmployeeT_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Cons_TransactionT_VendorT_VendorId",
                        column: x => x.VendorId,
                        principalTable: "VendorT",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AssetAccessHistoryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetAccessoryId = table.Column<int>(type: "int", nullable: false),
                    MainAssetId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: true),
                    AssignedDateMainAss = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UnassignedDateMainAss = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetAccessHistoryT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetAccessHistoryT_AssetAccessoryT_AssetAccessoryId",
                        column: x => x.AssetAccessoryId,
                        principalTable: "AssetAccessoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetAccessHistoryT_AssetMasterT_MainAssetId",
                        column: x => x.MainAssetId,
                        principalTable: "AssetMasterT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetAccessHistoryT_EmployeeT_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MainAssetAccessoriesT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetMasterId = table.Column<int>(type: "int", nullable: false),
                    AssetMasterCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetAccessoryId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    DateUsed = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateStatusChanged = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateAdded = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainAssetAccessoriesT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainAssetAccessoriesT_AssetAccessoryT_AssetAccessoryId",
                        column: x => x.AssetAccessoryId,
                        principalTable: "AssetAccessoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MainAssetAccessoriesT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MainAssetAccessoriesT_AssetMasterT_AssetMasterId",
                        column: x => x.AssetMasterId,
                        principalTable: "AssetMasterT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MainAssetAccessoriesT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssetLicenseHistoryT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetLicenseId = table.Column<int>(type: "int", nullable: false),
                    MainAssetId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: true),
                    AssignedDateMainAss = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UnassignedDateMainAss = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetLicenseHistoryT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetLicenseHistoryT_AssetLicenseT_AssetLicenseId",
                        column: x => x.AssetLicenseId,
                        principalTable: "AssetLicenseT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetLicenseHistoryT_AssetMasterT_MainAssetId",
                        column: x => x.MainAssetId,
                        principalTable: "AssetMasterT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssetLicenseHistoryT_EmployeeT_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeT",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MainAssetLicensesT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetMasterId = table.Column<int>(type: "int", nullable: false),
                    AssetMasterCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssetLicenseId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: false),
                    DateUsed = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateStatusChanged = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateAdded = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainAssetLicensesT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainAssetLicensesT_AssetCategoryT_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "AssetCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MainAssetLicensesT_AssetLicenseT_AssetLicenseId",
                        column: x => x.AssetLicenseId,
                        principalTable: "AssetLicenseT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MainAssetLicensesT_AssetMasterT_AssetMasterId",
                        column: x => x.AssetMasterId,
                        principalTable: "AssetMasterT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MainAssetLicensesT_AssetSubCategoryT_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "AssetSubCategoryT",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccessImgLogT_CategoryId",
                table: "AccessImgLogT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AccessImgLogT_SubCategoryId",
                table: "AccessImgLogT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AnnouncementT_StatusId",
                table: "AnnouncementT",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessHistoryT_AssetAccessoryId",
                table: "AssetAccessHistoryT",
                column: "AssetAccessoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessHistoryT_EmployeeId",
                table: "AssetAccessHistoryT",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessHistoryT_MainAssetId",
                table: "AssetAccessHistoryT",
                column: "MainAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessImageT_CategoryId",
                table: "AssetAccessImageT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessImageT_SubCategoryId",
                table: "AssetAccessImageT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessoryT_AssetStatusId",
                table: "AssetAccessoryT",
                column: "AssetStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessoryT_CategoryId",
                table: "AssetAccessoryT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessoryT_CreatedById",
                table: "AssetAccessoryT",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessoryT_MainAssetId",
                table: "AssetAccessoryT",
                column: "MainAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessoryT_SubCategory2Id",
                table: "AssetAccessoryT",
                column: "SubCategory2Id");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessoryT_SubCategoryId",
                table: "AssetAccessoryT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetAccessoryT_TypeId",
                table: "AssetAccessoryT",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetImageT_CategoryId",
                table: "AssetImageT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetImageT_SubCategoryId",
                table: "AssetImageT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLastCheckT_MainAssetId",
                table: "AssetLastCheckT",
                column: "MainAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLicenseHistoryT_AssetLicenseId",
                table: "AssetLicenseHistoryT",
                column: "AssetLicenseId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLicenseHistoryT_EmployeeId",
                table: "AssetLicenseHistoryT",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLicenseHistoryT_MainAssetId",
                table: "AssetLicenseHistoryT",
                column: "MainAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLicenseT_AssetStatusId",
                table: "AssetLicenseT",
                column: "AssetStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLicenseT_CategoryId",
                table: "AssetLicenseT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLicenseT_CreatedById",
                table: "AssetLicenseT",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLicenseT_MainAssetId",
                table: "AssetLicenseT",
                column: "MainAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLicenseT_SubCategory2Id",
                table: "AssetLicenseT",
                column: "SubCategory2Id");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLicenseT_SubCategoryId",
                table: "AssetLicenseT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetLicenseT_TypeId",
                table: "AssetLicenseT",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMasterHistoryT_EmployeeId",
                table: "AssetMasterHistoryT",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMasterHistoryT_MainAssetId",
                table: "AssetMasterHistoryT",
                column: "MainAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMasterT_AreaId",
                table: "AssetMasterT",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMasterT_AssetStatusId",
                table: "AssetMasterT",
                column: "AssetStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMasterT_CategoryId",
                table: "AssetMasterT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMasterT_CreatedById",
                table: "AssetMasterT",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMasterT_EmployeeId",
                table: "AssetMasterT",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMasterT_SubCategory2Id",
                table: "AssetMasterT",
                column: "SubCategory2Id");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMasterT_SubCategoryId",
                table: "AssetMasterT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMasterT_TypeId",
                table: "AssetMasterT",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetSubCategory2T_CategoryId",
                table: "AssetSubCategory2T",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetSubCategory2T_SubCategoryId",
                table: "AssetSubCategory2T",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetSubCategoryT_CategoryId",
                table: "AssetSubCategoryT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssLicenseImageT_CategoryId",
                table: "AssLicenseImageT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AssLicenseImageT_SubCategoryId",
                table: "AssLicenseImageT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogsArchiveT_EmployeeUserId",
                table: "AuditLogsArchiveT",
                column: "EmployeeUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditlogsT_EmployeeUserId",
                table: "AuditlogsT",
                column: "EmployeeUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Cons_TransactionT_ConsumableId",
                table: "Cons_TransactionT",
                column: "ConsumableId");

            migrationBuilder.CreateIndex(
                name: "IX_Cons_TransactionT_CreatedById",
                table: "Cons_TransactionT",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Cons_TransactionT_DepartmentId",
                table: "Cons_TransactionT",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Cons_TransactionT_EmployeeId",
                table: "Cons_TransactionT",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Cons_TransactionT_VendorId",
                table: "Cons_TransactionT",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableImageT_CategoryId",
                table: "ConsumableImageT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableImageT_SubCategoryId",
                table: "ConsumableImageT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumablesT_AreaId",
                table: "ConsumablesT",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumablesT_CategoryId",
                table: "ConsumablesT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumablesT_CreatedById",
                table: "ConsumablesT",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumablesT_SubCategory2Id",
                table: "ConsumablesT",
                column: "SubCategory2Id");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumablesT_SubCategoryId",
                table: "ConsumablesT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumablesT_TypeId",
                table: "ConsumablesT",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumablesT_UOMId",
                table: "ConsumablesT",
                column: "UOMId");

            migrationBuilder.CreateIndex(
                name: "IX_DepartmentT_DivisionId",
                table: "DepartmentT",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentT_DepartmentId",
                table: "DocumentT",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentT_DivisionId",
                table: "DocumentT",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_LeaveCreditT_EmployeeId",
                table: "Emp_LeaveCreditT",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_LeaveHistoryT_EmployeeId",
                table: "Emp_LeaveHistoryT",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_LeaveHistoryT_LeaveTypeId",
                table: "Emp_LeaveHistoryT",
                column: "LeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_PayrollT_CashbondId",
                table: "Emp_PayrollT",
                column: "CashbondId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_PayrollT_RateTypeId",
                table: "Emp_PayrollT",
                column: "RateTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_PayrollT_RestDayId",
                table: "Emp_PayrollT",
                column: "RestDayId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_PayrollT_ScheduleTypeId",
                table: "Emp_PayrollT",
                column: "ScheduleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_PosHistoryT_EmploymentStatusId",
                table: "Emp_PosHistoryT",
                column: "EmploymentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_PosHistoryT_NewAreaId",
                table: "Emp_PosHistoryT",
                column: "NewAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_PosHistoryT_NewDepartmentId",
                table: "Emp_PosHistoryT",
                column: "NewDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_PosHistoryT_NewPositionId",
                table: "Emp_PosHistoryT",
                column: "NewPositionId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_RateHistoryT_EmployeeId",
                table: "Emp_RateHistoryT",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Emp_RateHistoryT_PositionId",
                table: "Emp_RateHistoryT",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeT_AreaId",
                table: "EmployeeT",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeT_CivilStatusId",
                table: "EmployeeT",
                column: "CivilStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeT_DepartmentId",
                table: "EmployeeT",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeT_DivisionId",
                table: "EmployeeT",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeT_EmerRelationshipId",
                table: "EmployeeT",
                column: "EmerRelationshipId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeT_EmploymentStatusId",
                table: "EmployeeT",
                column: "EmploymentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeT_GenderId",
                table: "EmployeeT",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeT_StatusId",
                table: "EmployeeT",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeT_SubPositionId",
                table: "EmployeeT",
                column: "SubPositionId");

            migrationBuilder.CreateIndex(
                name: "IX_EmpPictureT_DepartmentId",
                table: "EmpPictureT",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EmpPictureT_DivisionId",
                table: "EmpPictureT",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAssetAccessoriesT_AssetAccessoryId",
                table: "MainAssetAccessoriesT",
                column: "AssetAccessoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAssetAccessoriesT_AssetMasterId",
                table: "MainAssetAccessoriesT",
                column: "AssetMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAssetAccessoriesT_CategoryId",
                table: "MainAssetAccessoriesT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAssetAccessoriesT_SubCategoryId",
                table: "MainAssetAccessoriesT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAssetImgLogT_CategoryId",
                table: "MainAssetImgLogT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAssetImgLogT_SubCategoryId",
                table: "MainAssetImgLogT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAssetLicensesT_AssetLicenseId",
                table: "MainAssetLicensesT",
                column: "AssetLicenseId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAssetLicensesT_AssetMasterId",
                table: "MainAssetLicensesT",
                column: "AssetMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAssetLicensesT_CategoryId",
                table: "MainAssetLicensesT",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAssetLicensesT_SubCategoryId",
                table: "MainAssetLicensesT",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PositionT_AreaId",
                table: "PositionT",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_PositionT_DepartmentId",
                table: "PositionT",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PositionT_DivisionId",
                table: "PositionT",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionT_DepartmentId",
                table: "SectionT",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionT_DivisionId",
                table: "SectionT",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_SubPositionT_AreaId",
                table: "SubPositionT",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_SubPositionT_DepartmentId",
                table: "SubPositionT",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_SubPositionT_DivisionId",
                table: "SubPositionT",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_SubPositionT_PositionId",
                table: "SubPositionT",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserMasterT_EmployeeId",
                table: "UserMasterT",
                column: "EmployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccessImgLogT");

            migrationBuilder.DropTable(
                name: "AccessoryRemarksT");

            migrationBuilder.DropTable(
                name: "AnnouncementT");

            migrationBuilder.DropTable(
                name: "AssetAccessHistoryT");

            migrationBuilder.DropTable(
                name: "AssetAccessImageT");

            migrationBuilder.DropTable(
                name: "AssetImageT");

            migrationBuilder.DropTable(
                name: "AssetLastCheckT");

            migrationBuilder.DropTable(
                name: "AssetLicenseHistoryT");

            migrationBuilder.DropTable(
                name: "AssetLicenseRemarksT");

            migrationBuilder.DropTable(
                name: "AssetMasterHistoryT");

            migrationBuilder.DropTable(
                name: "AssLicenseImageT");

            migrationBuilder.DropTable(
                name: "AuditLogsArchiveT");

            migrationBuilder.DropTable(
                name: "AuditlogsT");

            migrationBuilder.DropTable(
                name: "BioIPModel");

            migrationBuilder.DropTable(
                name: "BioModelArchiveT");

            migrationBuilder.DropTable(
                name: "BioModelT");

            migrationBuilder.DropTable(
                name: "Cons_TransactionT");

            migrationBuilder.DropTable(
                name: "ConsumableImageT");

            migrationBuilder.DropTable(
                name: "ConsumableRemarksT");

            migrationBuilder.DropTable(
                name: "DocumentT");

            migrationBuilder.DropTable(
                name: "Emp_AddressT");

            migrationBuilder.DropTable(
                name: "Emp_CollegeT");

            migrationBuilder.DropTable(
                name: "Emp_DoctorateT");

            migrationBuilder.DropTable(
                name: "Emp_EmploymentDateT");

            migrationBuilder.DropTable(
                name: "Emp_EvaluationT");

            migrationBuilder.DropTable(
                name: "Emp_LeaveCreditT");

            migrationBuilder.DropTable(
                name: "Emp_LeaveHistoryT");

            migrationBuilder.DropTable(
                name: "Emp_LicenseT");

            migrationBuilder.DropTable(
                name: "Emp_MasteralT");

            migrationBuilder.DropTable(
                name: "Emp_OtherEducT");

            migrationBuilder.DropTable(
                name: "Emp_PayrollT");

            migrationBuilder.DropTable(
                name: "Emp_PosHistoryT");

            migrationBuilder.DropTable(
                name: "Emp_PrimaryT");

            migrationBuilder.DropTable(
                name: "Emp_ProfBackgroundT");

            migrationBuilder.DropTable(
                name: "Emp_RateHistoryT");

            migrationBuilder.DropTable(
                name: "Emp_SecondaryT");

            migrationBuilder.DropTable(
                name: "Emp_SeniorHST");

            migrationBuilder.DropTable(
                name: "Emp_TrainingT");

            migrationBuilder.DropTable(
                name: "Emp_UndergraduateT");

            migrationBuilder.DropTable(
                name: "EmpPictureT");

            migrationBuilder.DropTable(
                name: "ExtractLogsModel");

            migrationBuilder.DropTable(
                name: "ExtractLogsModelArchive");

            migrationBuilder.DropTable(
                name: "InactiveStatusT");

            migrationBuilder.DropTable(
                name: "MainAssetAccessoriesT");

            migrationBuilder.DropTable(
                name: "MainAssetImgLogT");

            migrationBuilder.DropTable(
                name: "MainAssetLicensesT");

            migrationBuilder.DropTable(
                name: "MainRemarksT");

            migrationBuilder.DropTable(
                name: "PositionComAppT");

            migrationBuilder.DropTable(
                name: "PositionEducT");

            migrationBuilder.DropTable(
                name: "PositionKnowledgeT");

            migrationBuilder.DropTable(
                name: "PositionTechSkillT");

            migrationBuilder.DropTable(
                name: "PositionWorkExpT");

            migrationBuilder.DropTable(
                name: "PosMPExternalT");

            migrationBuilder.DropTable(
                name: "SectionT");

            migrationBuilder.DropTable(
                name: "ShiftTimetableT");

            migrationBuilder.DropTable(
                name: "UserMasterT");

            migrationBuilder.DropTable(
                name: "UserRoleT");

            migrationBuilder.DropTable(
                name: "ConsumablesT");

            migrationBuilder.DropTable(
                name: "VendorT");

            migrationBuilder.DropTable(
                name: "LeaveTypesT");

            migrationBuilder.DropTable(
                name: "CashBondT");

            migrationBuilder.DropTable(
                name: "RateTypeT");

            migrationBuilder.DropTable(
                name: "RestDayT");

            migrationBuilder.DropTable(
                name: "ScheduleTypeT");

            migrationBuilder.DropTable(
                name: "AssetAccessoryT");

            migrationBuilder.DropTable(
                name: "AssetLicenseT");

            migrationBuilder.DropTable(
                name: "UOMT");

            migrationBuilder.DropTable(
                name: "AssetMasterT");

            migrationBuilder.DropTable(
                name: "AssetStatusT");

            migrationBuilder.DropTable(
                name: "AssetSubCategory2T");

            migrationBuilder.DropTable(
                name: "AssetTypesT");

            migrationBuilder.DropTable(
                name: "EmployeeT");

            migrationBuilder.DropTable(
                name: "AssetSubCategoryT");

            migrationBuilder.DropTable(
                name: "CivilStatusT");

            migrationBuilder.DropTable(
                name: "EmerRelationshipT");

            migrationBuilder.DropTable(
                name: "EmploymentStatusT");

            migrationBuilder.DropTable(
                name: "GenderT");

            migrationBuilder.DropTable(
                name: "StatusT");

            migrationBuilder.DropTable(
                name: "SubPositionT");

            migrationBuilder.DropTable(
                name: "AssetCategoryT");

            migrationBuilder.DropTable(
                name: "PositionT");

            migrationBuilder.DropTable(
                name: "AreaT");

            migrationBuilder.DropTable(
                name: "DepartmentT");

            migrationBuilder.DropTable(
                name: "DivisionT");
        }
    }
}
