using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.EmployeeM.EducationM
{
    public class Emp_OtherEducT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        //Others
        public int Id { get; set; }
        public string Verify_Id { get; set; } = string.Empty;
        public string OthersSchoolType { get; set; } = string.Empty;
        public string OthersSchoolName { get; set; } = string.Empty;
        public string OthersSchoolLoc { get; set; } = string.Empty;
        public string OthersAward { get; set; } = string.Empty;
        public string OthersSchoolYear { get; set; } = string.Empty;
        public string OthersCourse { get; set; } = string.Empty;
    }
}
