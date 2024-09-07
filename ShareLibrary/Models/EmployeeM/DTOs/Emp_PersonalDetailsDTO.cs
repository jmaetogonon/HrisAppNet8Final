using ShareLibrary.Models.StaticDataM;
using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;

namespace ShareLibrary.Models.EmployeeM.DTOs
{
    public class Emp_PersonalDetailsDTO
    {
        public int Id { get; set; }
        public string Verify_Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public string LastName { get; set; } = string.Empty;

        public string MiddleName { get; set; } = string.Empty;
        public string Extension { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Value must be digits only")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public string Email { get; set; } = string.Empty;

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Value must be a number with optional decimal points")]
        public int? Height { get; set; }

        [RegularExpression(@"^\d+(\.\d+)?$", ErrorMessage = "Value must be a number with optional decimal points")]
        public int? Weight { get; set; }

        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime? Birthdate { get; set; }

        public int Age { get; set; }

        [Required(ErrorMessage = "Please fill out this field.")]
        public string Nationality { get; set; } = string.Empty;

        public GenderT? Gender { get; set; }

        [IsZeroValidation]
        public int GenderId { get; set; } //FK

        public CivilStatusT? CivilStatus { get; set; }

        [IsZeroValidation]
        public int CivilStatusId { get; set; } //FK

        public string Religion { get; set; } = string.Empty;


        [RegularExpression("^[0-9]+$", ErrorMessage = "Value must be digits only")]
        public string TINNum { get; set; } = string.Empty;

        [RegularExpression("^[0-9]+$", ErrorMessage = "Value must be digits only")]
        public string SSSNum { get; set; } = string.Empty;

        [RegularExpression("^[0-9]+$", ErrorMessage = "Value must be digits only")]
        public string PhilHealthNum { get; set; } = string.Empty;

        [RegularExpression("^[0-9]+$", ErrorMessage = "Value must be digits only")]
        public string HDMFNum { get; set; } = string.Empty;
    }
}