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

        //USER
        public DbSet<UserMasterT> UserMasterT { get; set; }
    }
}