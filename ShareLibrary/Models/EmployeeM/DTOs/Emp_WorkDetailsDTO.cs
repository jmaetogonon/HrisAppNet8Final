using ShareLibrary.Models.MasterDataM;
using ShareLibrary.Models.StaticDataM;
using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;

namespace ShareLibrary.Models.EmployeeM.DTOs
{
    public class Emp_WorkDetailsDTO
    {
        public int Id { get; set; }

        public string Verify_Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public string EmployeeNo { get; set; } = string.Empty;

        public string BiometricID { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime DateHired { get; set; } = DateTime.Now;

        public EmploymentStatusT? EmploymentStatus { get; set; }

        [IsZeroValidation]
        public int EmploymentStatusId { get; set; } = 1;//FK

        public AreaT? Area { get; set; }

        [IsZeroValidation]
        public int AreaId { get; set; } //FK

        public DivisionT? Division { get; set; }

        [IsZeroValidation]
        public int DivisionId { get; set; } //FK

        public DepartmentT? Department { get; set; }

        [IsZeroValidation]
        public int DepartmentId { get; set; } //FK

        public int SectionId { get; set; } //NOT FK

        [IsZeroValidation]
        public int SubPositionId { get; set; } //FK

        public StatusT? Status { get; set; }

        public int StatusId { get; set; } = 1;//FK
        public DateTime? DateInactiveStatus { get; set; }

        //prob
        public DateTime? ProbationStartDate { get; set; }

        public DateTime? ProbationEndDate { get; set; }

        //casual
        public DateTime? CasualStartDate { get; set; }

        public DateTime? CasualEndDate { get; set; }

        //regular
        public DateTime? RegularizationDate { get; set; }

        public DateTime? ResignationDate { get; set; }

        //casual
        public DateTime? FixedStartDate { get; set; }

        public DateTime? FixedEndDate { get; set; }

        //proj
        public DateTime? ProjStartDate { get; set; }

        public DateTime? ProjEndDate { get; set; }

        //COMPENSATION PACKAGE
        [Required(ErrorMessage = "Please fill out this field.")]
        public string Rate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime RateEffectivityDate { get; set; } = DateTime.Now;

        public RateTypeT? RateType { get; set; }

        [IsZeroValidation]
        public int RateTypeId { get; set; }

        public CashBondT? CashBond { get; set; }

        [IsZeroValidation]
        public int CashBondId { get; set; }

        public string MealAllowance { get; set; } = string.Empty;
        public string BankAcc { get; set; } = string.Empty;
    }
}