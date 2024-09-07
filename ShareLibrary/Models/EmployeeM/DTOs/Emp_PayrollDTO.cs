using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.EmployeeM.DTOs
{
    public class Emp_PayrollDTO
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string Verify_Id { get; set; } = string.Empty;

        public decimal Rate { get; set; } = 0M;
        public string BiometricID { get; set; } = string.Empty;

    }
}
