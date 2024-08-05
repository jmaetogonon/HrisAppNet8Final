using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.AssetMasterDataM
{
    public class AssetCategoryT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string ACat_Code { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string ACat_Name { get; set; } = string.Empty;
    }
}
