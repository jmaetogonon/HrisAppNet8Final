using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.AttendanceM
{
    public class LeaveTypesT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Please fill out this field.")]
        public string Name { get; set; } = string.Empty;
        [IsZeroValidation(ErrorMessage = "Please enter a valid value.")]
        public double Unit { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
