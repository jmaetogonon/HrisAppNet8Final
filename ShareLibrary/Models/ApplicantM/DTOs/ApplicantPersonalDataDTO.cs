using ShareLibrary.Models.StaticDataM;
using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;

namespace ShareLibrary.Models.ApplicantM.DTOs
{
    public class ApplicantPersonalDataDTO
    {
        public int Id { get; set; }
        public string Verify_Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public string PositionApplied1 { get; set; } = string.Empty;
        public string PositionApplied2 { get; set; } = string.Empty;
        public decimal PresentSalary { get; set; }
        public decimal ExpectedSalary { get; set; }
        [Required(ErrorMessage = "Please fill out this field.")]
        public string SourceOfApplication { get; set; } = string.Empty;


        //PERSONAL BACKGROUND
        [Required(ErrorMessage = "Please fill out this field.")]
        public string FirstName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string LastName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Extension { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public string MobileNumber { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime? Birthdate { get; set; }
        [IsZeroValidation(ErrorMessage = "Please enter a valid amount.")]
        public int Age { get; set; }

        public int? Height { get; set; }
        public int? Weight { get; set; }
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
        public string TIN { get; set; } = string.Empty;

        [RegularExpression("^[0-9]+$", ErrorMessage = "Value must be digits only")]
        public string SSS { get; set; } = string.Empty;

        [RegularExpression("^[0-9]+$", ErrorMessage = "Value must be digits only")]
        public string PagIbig { get; set; } = string.Empty; //HDMFNum

        [RegularExpression("^[0-9]+$", ErrorMessage = "Value must be digits only")]
        public string Philhealth { get; set; } = string.Empty;


        //EMERGENCY CONTACT
        [Required(ErrorMessage = "Please fill out this field.")]
        public string EmerName { get; set; } = string.Empty;
        public EmerRelationshipT? EmerRelationship { get; set; }
        [IsZeroValidation]
        public int EmerRelationshipId { get; set; } //FK
        [Required(ErrorMessage = "Please fill out this field.")]
        public string EmerAddress { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string EmerMobNum { get; set; } = string.Empty;

        //ADDRESS
        //current
        [Required(ErrorMessage = "Please fill out this field.")]
        public string CurrentAdd { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string CurrentCity { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string CurrentProvince { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string CurrentZipCode { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string PermanentCountry { get; set; } = string.Empty;


        //permanent
        [Required(ErrorMessage = "Please fill out this field.")]
        public string PermanentAdd { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string PermanentCity { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string PermanentProvince { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string PermanentZipCode { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string CurrentCountry { get; set; } = string.Empty;


        //FAMILY 
        public string SpouseName { get; set; } = string.Empty;
        public string SpouseOccupation { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string MotherName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string MotherOccupation { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string FatherName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string FatherOccupation { get; set; } = string.Empty;
    }
}
