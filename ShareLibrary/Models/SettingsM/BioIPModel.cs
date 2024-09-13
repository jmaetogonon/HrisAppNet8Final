using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.SettingsM
{
    public class BioIPModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string Location { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string IP_Address { get; set; } = string.Empty;
        [IsZeroValidation(ErrorMessage = "Please enter a valid value.")]
        public int Port { get; set; } = 4370;
        public string Device_Info { get; set; } = string.Empty;
        [IsZeroValidation(ErrorMessage = "Please enter a valid value.")]
        public int Machine { get; set; } = 1;
        public DateTime Machine_Reg { get; set; } = DateTime.Now;
        public bool Is_AM { get; set; } = true;
        public bool Is_PM { get; set; } = true;
        public string Status { get; set; } = "Active";

        public string Res_Status { get; set; } = string.Empty; //Open, Close, Error
        [IsZeroValidation]
        public int AreaId { get; set; }

    }
}
