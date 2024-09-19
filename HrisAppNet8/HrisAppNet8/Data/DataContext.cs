using ShareLibrary.Models.ApplicantM;
using ShareLibrary.Models.ApplicantM.AppEduc;
using ShareLibrary.Models.ApplicantM.AppFamily;
using ShareLibrary.Models.AttendanceM;
using ShareLibrary.Models.AttendanceM.AttendancesM;
using ShareLibrary.Models.EmployeeM.EducationM;
using ShareLibrary.Models.SettingsM;

namespace HrisAppNet8.Data
{
    public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
    {
        //MASTER DATA
        public DbSet<AreaT> AreaT { get; set; }

        public DbSet<DepartmentT> DepartmentT { get; set; }
        public DbSet<DivisionT> DivisionT { get; set; }
        public DbSet<SectionT> SectionT { get; set; }
        public DbSet<PositionT> PositionT { get; set; }
        public DbSet<SubPositionT> SubPositionT { get; set; }
        public DbSet<PosMPExternalT> PosMPExternalT { get; set; }
        public DbSet<PositionEducT> PositionEducT { get; set; }
        public DbSet<PositionWorkExpT> PositionWorkExpT { get; set; }
        public DbSet<PositionTechSkillT> PositionTechSkillT { get; set; }
        public DbSet<PositionKnowledgeT> PositionKnowledgeT { get; set; }
        public DbSet<PositionComAppT> PositionComAppT { get; set; }
        public DbSet<UOMT> UOMT { get; set; }
        public DbSet<VendorT> VendorT { get; set; }

        //ANNOUNCEMENT
        public DbSet<AnnouncementT> AnnouncementT { get; set; }

        //EMPLOYEE
        public DbSet<EmployeeT> EmployeeT { get; set; }

        public DbSet<Emp_AddressT> Emp_AddressT { get; set; }
        public DbSet<Emp_EmploymentDateT> Emp_EmploymentDateT { get; set; }
        public DbSet<Emp_PayrollT> Emp_PayrollT { get; set; }
        public DbSet<EmpPictureT> EmpPictureT { get; set; }
        public DbSet<DocumentT> DocumentT { get; set; }
        public DbSet<Emp_PosHistoryT> Emp_PosHistoryT { get; set; }
        public DbSet<Emp_RateHistoryT> Emp_RateHistoryT { get; set; }
        public DbSet<Emp_EvaluationT> Emp_EvaluationT { get; set; }
        public DbSet<Emp_LeaveCreditT> Emp_LeaveCreditT { get; set; }
        public DbSet<Emp_LeaveHistoryT> Emp_LeaveHistoryT { get; set; }

        //EMPLOYEE - EDUCATIOn
        public DbSet<Emp_CollegeT> Emp_CollegeT { get; set; }

        public DbSet<Emp_DoctorateT> Emp_DoctorateT { get; set; }
        public DbSet<Emp_MasteralT> Emp_MasteralT { get; set; }
        public DbSet<Emp_OtherEducT> Emp_OtherEducT { get; set; }
        public DbSet<Emp_PrimaryT> Emp_PrimaryT { get; set; }
        public DbSet<Emp_SecondaryT> Emp_SecondaryT { get; set; }
        public DbSet<Emp_SeniorHST> Emp_SeniorHST { get; set; }
        public DbSet<Emp_UndergraduateT> Emp_UndergraduateT { get; set; }
        public DbSet<Emp_LicenseT> Emp_LicenseT { get; set; }
        public DbSet<Emp_TrainingT> Emp_TrainingT { get; set; }
        public DbSet<Emp_ProfBackgroundT> Emp_ProfBackgroundT { get; set; }

        //STATIC DATA
        public DbSet<CivilStatusT> CivilStatusT { get; set; }

        public DbSet<InactiveStatusT> InactiveStatusT { get; set; }
        public DbSet<CashBondT> CashBondT { get; set; }
        public DbSet<RateTypeT> RateTypeT { get; set; }
        public DbSet<RestDayT> RestDayT { get; set; }
        public DbSet<EmerRelationshipT> EmerRelationshipT { get; set; }
        public DbSet<EmploymentStatusT> EmploymentStatusT { get; set; }
        public DbSet<GenderT> GenderT { get; set; }
        public DbSet<StatusT> StatusT { get; set; }
        public DbSet<AssetStatusT> AssetStatusT { get; set; }

        //USER
        public DbSet<UserMasterT> UserMasterT { get; set; }

        public DbSet<UserRoleT> UserRoleT { get; set; }
        public DbSet<AuditlogsT> AuditlogsT { get; set; }
        public DbSet<AuditLogsArchiveT> AuditLogsArchiveT { get; set; }

        //ASSET MASTER DATA
        public DbSet<AssetTypesT> AssetTypesT { get; set; }

        public DbSet<AssetCategoryT> AssetCategoryT { get; set; }
        public DbSet<AssetSubCategoryT> AssetSubCategoryT { get; set; }
        public DbSet<AssetSubCategory2T> AssetSubCategory2T { get; set; }

        public DbSet<AssetAccessoryT> AssetAccessoryT { get; set; }
        public DbSet<AssetAccessImageT> AssetAccessImageT { get; set; }
        public DbSet<AccessoryRemarksT> AccessoryRemarksT { get; set; }
        public DbSet<AssetAccessHistoryT> AssetAccessHistoryT { get; set; }
        public DbSet<AccessImgLogT> AccessImgLogT { get; set; }

        public DbSet<AssetMasterT> AssetMasterT { get; set; }
        public DbSet<AssetImageT> AssetImageT { get; set; }
        public DbSet<MainRemarksT> MainRemarksT { get; set; }
        public DbSet<MainAssetImgLogT> MainAssetImgLogT { get; set; }
        public DbSet<AssetMasterHistoryT> AssetMasterHistoryT { get; set; }
        public DbSet<AssetLastCheckT> AssetLastCheckT { get; set; }
        public DbSet<MainAssetAccessoriesT> MainAssetAccessoriesT { get; set; }
        public DbSet<MainAssetLicensesT> MainAssetLicensesT { get; set; }

        public DbSet<AssetLicenseT> AssetLicenseT { get; set; }
        public DbSet<AssetLicenseHistoryT> AssetLicenseHistoryT { get; set; }
        public DbSet<AssetLicenseRemarksT> AssetLicenseRemarksT { get; set; }
        public DbSet<AssLicenseImageT> AssLicenseImageT { get; set; }

        public DbSet<ConsumablesT> ConsumablesT { get; set; }
        public DbSet<ConsumableRemarksT> ConsumableRemarksT { get; set; }
        public DbSet<Cons_TransactionT> Cons_TransactionT { get; set; }
        public DbSet<ConsumableImageT> ConsumableImageT { get; set; }

        //ATTENDANCE
        public DbSet<LeaveTypesT> LeaveTypesT { get; set; }

        public DbSet<ShiftTimetableT> ShiftTimetableT { get; set; }
        public DbSet<BioModelT> BioModelT { get; set; }
        public DbSet<BioModelArchiveT> BioModelArchiveT { get; set; }

        //SETTINGS
        public DbSet<BioIPModel> BioIPModel { get; set; }

        public DbSet<ExtractLogsModel> ExtractLogsModel { get; set; }
        public DbSet<ExtractLogsModelArchive> ExtractLogsModelArchive { get; set; }

        //APPLICANT
        public DbSet<ApplicantT> ApplicantT { get; set; }
        public DbSet<App_AddressT> App_AddressT { get; set; }
        public DbSet<App_PictureT> App_PictureT { get; set; }
        public DbSet<App_SiblingT> App_SiblingT { get; set; }
        public DbSet<App_ChildrenT> App_ChildrenT { get; set; }
        public DbSet<App_CollegeT> App_CollegeT { get; set; }
        public DbSet<App_DoctorateT> App_DoctorateT { get; set; }
        public DbSet<App_LicenseT> App_LicenseT { get; set; }
        public DbSet<App_MasteralT> App_MasteralT { get; set; }
        public DbSet<App_OtherEducT> App_OtherEducT { get; set; }
        public DbSet<App_PrimaryT> App_PrimaryT { get; set; }
        public DbSet<App_ProfBackgroundT> App_ProfBackgroundT { get; set; }
        public DbSet<App_SecondaryT> App_SecondaryT { get; set; }
        public DbSet<App_SeniorHST> App_SeniorHST { get; set; }
        public DbSet<App_TrainingT> App_TrainingT { get; set; }
        public DbSet<App_UndergraduateT> App_UndergraduateT { get; set; }
        public DbSet<App_OtherInfosT> App_OtherInfosT { get; set; }
        public DbSet<App_DocumentT> App_DocumentT { get; set; }
    }
}