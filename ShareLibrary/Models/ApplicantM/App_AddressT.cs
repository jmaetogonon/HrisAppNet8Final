using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShareLibrary.Models.ApplicantM
{
    public class App_AddressT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public string Verify_Id { get; set; } = string.Empty;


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
    }
}
