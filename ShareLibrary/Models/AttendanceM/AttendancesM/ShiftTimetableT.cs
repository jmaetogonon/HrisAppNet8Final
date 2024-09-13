using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.AttendanceM.AttendancesM
{
    public class ShiftTimetableT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "This field is required")]
        public string Timetable_Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "This field is required")]
        public DateTime? OnDuty_Time { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public DateTime? OffDuty_Time { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public DateTime? Begin_C_In { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public DateTime? Ending_C_In { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public DateTime? Begin_C_Out { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public DateTime? Ending_C_Out { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public int Workday_Count { get; set; } = 1;
        [Required(ErrorMessage = "This field is required")]
        public int Minute_Count { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public int Late_Time { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public int LeaveEarly_Time { get; set; }
        public bool Must_C_In { get; set; }
        public bool Must_C_Out { get; set; }
    }
}
