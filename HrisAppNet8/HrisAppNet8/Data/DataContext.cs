using ShareLibrary.Models.EmployeeM;
using ShareLibrary.Models.StaticDataM;
using ShareLibrary.Models.UserM;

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

        //EMPLOYEE
        public DbSet<EmployeeT> EmployeeT { get; set; }


        //STATIC DATA
        public DbSet<CivilStatusT> CivilStatusT { get; set; }
        public DbSet<EmerRelationshipT> EmerRelationshipT { get; set; }
        public DbSet<EmploymentStatusT> EmploymentStatusT { get; set; }
        public DbSet<GenderT> GenderT { get; set; }
        public DbSet<StatusT> StatusT { get; set; }

        //USER
        public DbSet<UserMasterT> UserMasterT { get; set; }
    }
}
