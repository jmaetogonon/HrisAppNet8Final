using ShareLibrary.Models.AssetMasterDataM;
using ShareLibrary.Models.AssetMonitoringM.Accessory;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.AssetMonitoringM.MainAss
{
    public class MainAssetAccessoriesT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public AssetMasterT? AssetMaster { get; set; }
        public int AssetMasterId { get; set; }

        public string AssetMasterCode { get; set; } = string.Empty;

        public AssetAccessoryT? AssetAccessory { get; set; }
        public int AssetAccessoryId { get; set; }

        public AssetCategoryT? Category { get; set; }
        public int CategoryId { get; set; }

        public AssetSubCategoryT? SubCategory { get; set; }
        public int SubCategoryId { get; set; }

        public DateTime? DateUsed { get; set; }
        public DateTime? DateStatusChanged { get; set; }
        public DateTime? DateAdded { get; set; } = DateTime.Now;
    }
}
