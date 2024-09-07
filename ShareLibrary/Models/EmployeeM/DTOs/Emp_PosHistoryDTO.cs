using ShareLibrary.Models.MasterDataM;
using ShareLibrary.Models.StaticDataM;
using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;

namespace ShareLibrary.Models.EmployeeM.DTOs
{
    public class Emp_PosHistoryDTO
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public AreaT? NewArea { get; set; }
        [IsZeroValidation]
        public int NewAreaId { get; set; }
        [IsZeroValidation]
        public int NewDivisionId { get; set; }
        public DepartmentT? NewDepartment { get; set; }
        [IsZeroValidation]
        public int NewDepartmentId { get; set; }
        public int NewSectionId { get; set; }

        public SubPositionT? NewPosition { get; set; }
        [IsZeroValidation]
        public int NewPositionId { get; set; }

        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime? DateStarted { get; set; }
        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime? DateEnded { get; set; }
        public DateTime? DateModified { get; set; }
        public string Verify_Id { get; set; } = string.Empty;

        public EmploymentStatusT? EmploymentStatus { get; set; }
        [IsZeroValidation]
        [Required(ErrorMessage = "Please select an item in the list.")]
        public int? EmploymentStatusId { get; set; }
    }
}
