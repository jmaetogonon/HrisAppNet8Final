using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.EmployeeM.EducationM
{
    public class Emp_SecondaryT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        //Secondary
        public int Id { get; set; }
        public string Verify_Id { get; set; } = string.Empty;
        public string SecSchoolName { get; set; } = string.Empty;
        public string SecSchoolLoc { get; set; } = string.Empty;
        public string SecAward { get; set; } = string.Empty;
        public string SecSchoolYear { get; set; } = string.Empty;
    }
}
