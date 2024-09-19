using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ShareLibrary.Models.StaticDataM;
using ShareLibrary.Models.ValidationsJm;

namespace ShareLibrary.Models.ApplicantM
{
    public class ApplicantT
    {

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string Verify_Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public string PositionApplied1 { get; set; } = string.Empty;
        public string PositionApplied2 { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,4)")]
        public decimal PresentSalary { get; set; }
        [Column(TypeName = "decimal(18,4)")]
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
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime Birthdate { get; set; }
        [Required(ErrorMessage = "Please fill out this field.")]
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

        //FAMILY
        public string SpouseName { get; set; } = string.Empty;
        public string SpouseOccupation { get; set; } = string.Empty;
        public string MotherName { get; set; } = string.Empty;
        public string MotherOccupation { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public string FatherOccupation { get; set; } = string.Empty;


        //EMERGENCY CONTACT
        [Required(ErrorMessage = "Please fill out this field.")]
        public string EmerName { get; set; } = string.Empty;
        public EmerRelationshipT? EmerRelationship { get; set; }
        public int EmerRelationshipId { get; set; } //FK
        [Required(ErrorMessage = "Please fill out this field.")]
        public string EmerAddress { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string EmerMobNum { get; set; } = string.Empty;

        DateTime CreatedOn { get; set; } = DateTime.Now;

        //Applicant , For Exam , For Interview ,
        // Initial Interview (Failed / Passed / For schedule / Scheduled), 
        // Applicant, Failed / Passed , If nag pass - For Interview
    }
}
