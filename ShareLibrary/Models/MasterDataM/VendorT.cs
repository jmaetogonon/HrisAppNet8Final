using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.MasterDataM
{
    public class VendorT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please fill out this field.")]
        public string Code { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string Name { get; set; } = string.Empty;

        public DateTime? CreatedOn { get; set; } = DateTime.Now;
    }
}
