namespace HrisAppNet8.Client.GlobalService
{
    public class TableCons
    {
        //STATIC DATA
        public List<StatusT> EMPSTATUS { get; set; } = [];
        public List<GenderT> GENDERS { get; set; } = [];
        public List<CivilStatusT> CIVILSTATUS { get; set; } = [];
        public List<UOMT> UOM { get; set; } = [];
        public List<EmerRelationshipT> EMERRELATIONSHIPS { get; set; } = [];
        public List<EmploymentStatusT> EMPLOYMENTSTATUS { get; set; } = [];
        public List<RateTypeT> RATETYPES { get; set; } = [];
        public List<CashBondT> CASHBONDS { get; set; } = [];
        public List<AssetStatusT> ASSETSTATUS { get; set; } = [];

        //MASTER DATA
        public List<AreaT> AREAS { get; set; } = [];
        public List<DivisionT> DIVISIONS { get; set; } = [];
        public List<DepartmentT> DEPARTMENTS { get; set; } = [];
        public List<SectionT> SECTIONS { get; set; } = [];
        public List<PositionT> POSITIONS { get; set; } = [];
        public List<SubPositionT> SUBPOSITIONS { get; set; } = [];
        public List<PosMPExternalT> POSEXTERNALS { get; set; } = [];
        public List<VendorT> VENDORS { get; set; } = [];

        //MASTERDATA - Pos

        public List<PositionEducT> POSEDUCS = [];
        public List<PositionWorkExpT> POSWORK = [];
        public List<PositionTechSkillT> POSTECH = [];
        public List<PositionKnowledgeT> POSTKNOW = [];
        public List<PositionComAppT> POSAPP = [];
        public List<Emp_PosHistoryT> POSITIONHISTORY = [];

        //ANNOUNCEMENT
        public List<AnnouncementT> ANNOUNCEMENTS { get; set; } = [];

        //EMPLOYEE
        public List<EmployeeT> EMPLOYEES { get; set; } = [];
        public List<Emp_EvaluationT> FOREVALUATIONS { get; set; } = [];
        public List<Emp_PayrollT> PAYROLLS { get; set; } = [];

        //ASSET MASTER DATA
        public List<AssetTypesT> ASSTYPES { get; set; } = [];
        public List<AssetCategoryT> ASSCATEGORIES { get; set; } = [];
        public List<AssetSubCategoryT> ASSSUBCATEGORIES { get; set; } = [];
        public List<AssetSubCategory2T> ASSSUBCATEGORIES2 { get; set; } = [];

        public List<AssetAccessoryT> ACCESSORIES { get; set; } = [];
        public List<AssetMasterT> MAINASSETS { get; set; } = [];
        public List<AssetLicenseT> LICENSES { get; set; } = [];
        public List<ConsumablesT> CONSUMABLES { get; set; } = [];

        public List<string> DIVISIONNAMES { get; set; } = [];

        //ATTENDANCE
        public List<LeaveTypesT> LEAVETYPES { get; set; } = [];
        public List<ShiftTimetableT> SHIFTTIMETABLES { get; set; } = [];
        public List<Emp_LeaveHistoryT> LEAVEHISTORIES { get; set; } = [];

        //USERS
        public List<UserMasterT> USERS { get; set; } = [];
        public List<UserRoleT> USERROLES { get; set; } = [];
        public List<AuditlogsT> AUDITLOGS { get; set; } = [];
        public List<string> EXISTINGEMPIDINUSERS { get; set; } = [];

        //ATTENDANCE SETTINGS
        public List<BioIPModel> BIOMETRICDEVICES { get; set; } = [];
        public List<ExtractLogsModel> EXTRACTLOGS { get; set; } = [];
        public List<BioModelT> ATTENDACERECORDS { get; set; } = [];

        //PARAMETERS
        public List<SubPositionT> ALLSELECTEDSUBPOS = [];
        public string AnnouncementType = "Announcement";
        public List<AccessoryRemarksT> AccessoryRemarksParam = [];
        public List<MainRemarksT> MainRemarksParam = [];
        public List<AssetLicenseRemarksT> LicenseRemarksParam = [];
        public List<ConsumableRemarksT> ConsumablesRemarksParam = [];
        public List<Emp_RateHistoryT> EmployeeRateHistory = [];



        //CURRENTUSER 
        public EmployeeT? CURRENTUSER { get; set; }
        public string CURRENTUSERPICTURE { get; set; } = "./images/icons/avatarorimage.jpg";
    }
}
