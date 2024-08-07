using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.AssetMonitoringM.MainAss
{
    public class AssetLastCheckT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public AssetMasterT? MainAsset { get; set; }
        public int? MainAssetId { get; set; }

        public DateTime? LastCheckDate { get; set; } = DateTime.Now;

        public string Remarks { get; set; } = string.Empty;
    }
}
