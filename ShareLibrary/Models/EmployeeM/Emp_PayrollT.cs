using ShareLibrary.Models.MasterDataM;
using ShareLibrary.Models.StaticDataM;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.EmployeeM
{
    public class Emp_PayrollT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public string Verify_Id { get; set; } = string.Empty;

        [Required]
        public string Rate { get; set; } = string.Empty;

        public RateTypeT? RateType { get; set; }
        public int RateTypeId { get; set; }
        public string Salary { get; set; } = string.Empty; //

        public CashBondT? Cashbond { get; set; }
        public int CashbondId { get; set; }

        public string MealAllowance { get; set; } = string.Empty;
        public string BiometricID { get; set; } = string.Empty;

        [RegularExpression("^[0-9]+$", ErrorMessage = "Value must be digits only")]
        public string BankAcc { get; set; } = string.Empty;

        //[RegularExpression("^[0-9]{12}$", ErrorMessage = "Value must be exactly 12 digits")]
        public string TINNum { get; set; } = string.Empty;

        public string SSSNum { get; set; } = string.Empty;

        public string PhilHealthNum { get; set; } = string.Empty;

        public string HDMFNum { get; set; } = string.Empty;

        public RestDayT? RestDay { get; set; }
        public int RestDayId { get; set; }

        public ScheduleTypeT? ScheduleType { get; set; }
        public int ScheduleTypeId { get; set; }

        public string Paytype { get; set; } = string.Empty;
    }
}
