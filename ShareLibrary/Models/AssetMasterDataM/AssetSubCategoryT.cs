using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.AssetMasterDataM
{
    public class AssetSubCategoryT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string ASubCat_Code { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string ASubCat_Name { get; set; } = string.Empty;
        public AssetCategoryT? Category { get; set; }
        [IsZeroValidation]
        public int CategoryId { get; set; }
    }
}
