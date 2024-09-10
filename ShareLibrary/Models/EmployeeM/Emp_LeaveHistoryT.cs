using ShareLibrary.Models.AttendanceM;
using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.EmployeeM
{
    public class Emp_LeaveHistoryT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime? From { get; set; }
        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime? To { get; set; }
        public string NoOfDays { get; set; } = "1";
        [Required(ErrorMessage = "Please fill out this field.")]
        public string Purpose { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? InsertedTime { get; set; } = DateTime.Now;
        public string ReadStatus { get; set; } = "Unread";

        public EmployeeT? Employee { get; set; }
        public int EmployeeId { get; set; }


        public LeaveTypesT? LeaveType { get; set; }
        [IsZeroValidation]
        public int LeaveTypeId { get; set; }
    }
}
