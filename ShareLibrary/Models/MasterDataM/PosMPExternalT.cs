using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.MasterDataM
{
    public class PosMPExternalT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Please fill out this field.")]
        public string External_Name { get; set; } = string.Empty;
        public string External_VerifyId { get; set; } = string.Empty;
    }
}
