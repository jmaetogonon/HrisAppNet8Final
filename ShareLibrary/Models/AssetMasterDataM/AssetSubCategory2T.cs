using ShareLibrary.Models.ValidationsJm;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.AssetMasterDataM
{
    public class AssetSubCategory2T
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public string ASubCat2_Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please fill out this field.")]
        public string ASubCat2_Name { get; set; } = string.Empty;

        public AssetCategoryT? Category { get; set; }

        [IsZeroValidation]
        public int CategoryId { get; set; }

        public AssetSubCategoryT? SubCategory { get; set; }

        [IsZeroValidation]
        public int SubCategoryId { get; set; }
    }
}