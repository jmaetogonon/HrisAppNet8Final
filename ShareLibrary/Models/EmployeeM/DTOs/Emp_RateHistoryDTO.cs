using ShareLibrary.Models.MasterDataM;
using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;

namespace ShareLibrary.Models.EmployeeM.DTOs
{
    public class Emp_RateHistoryDTO
    {
        public int Id { get; set; }

        public EmployeeT? Employee { get; set; }
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Please fill out this field.")]
        public string Rate { get; set; } = string.Empty;

        public DateTime? DateStarted { get; set; } = DateTime.Now;
        public DateTime? DateEnded { get; set; }
        public DateTime? DateModified { get; set; }

        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime? EffectivityDate { get; set; }
        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime? EffEndDate { get; set; }


        public SubPositionT? Position { get; set; }
        public int PositionId { get; set; }
    }
}
