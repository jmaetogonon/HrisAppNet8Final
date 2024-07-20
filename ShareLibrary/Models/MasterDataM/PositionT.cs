using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.MasterDataM
{
    public class PositionT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public string PosCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public string Name { get; set; } = string.Empty;

        public string VerifyId { get; set; } = string.Empty;

        //public DivisionT? Division { get; set; }
        [IsZeroValidation]
        public int DivisionId { get; set; } = 0;//FK

        //public DepartmentT? Department { get; set; }
        [IsZeroValidation]
        public int DepartmentId { get; set; } = 0;//FK

        //public SectionT? Section { get; set; }
        public int SectionId { get; set; } //FK

        //public AreaT? Area { get; set; }
        [IsZeroValidation]
        public int AreaId { get; set; } = 0;// FK

        public string JobSummary { get; set; } = string.Empty;
        public string PosEducation { get; set; } = string.Empty;
        public string WorkExperience { get; set; } = string.Empty;
        public string OtherCompetencies { get; set; } = string.Empty;
        public string Restrictions { get; set; } = string.Empty;
        public string PositionType { get; set; } = string.Empty;
        public string TemporaryDuration { get; set; } = string.Empty;
        public string Manpower { get; set; } = "Internal";

        //public PosMPExternalT? PosMPExternal { get; set; }
        public int PosMPExternalId { get; set; }

        public string Supervisory { get; set; } = "No"; //YesorNo
    }
}