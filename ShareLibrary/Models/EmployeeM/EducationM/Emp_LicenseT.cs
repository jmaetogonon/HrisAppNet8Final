using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.EmployeeM.EducationM
{
    public class Emp_LicenseT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string? Examination { get; set; } = string.Empty;
        public string? LicenseNo { get; set; } = string.Empty;
        public string? Rating { get; set; } = string.Empty;
        public DateTime? Date { get; set; } = DateTime.Now;
        public string? Verify_Id { get; set; }
    }
}
