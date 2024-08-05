using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShareLibrary.Models.AssetMonitoringM.Accessory
{
    public class AccessoryRemarksT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public string AccAssetCode { get; set; } = string.Empty;

        public string Remark { get; set; } = string.Empty;

        public DateTime? CreatedOn { get; set; } = DateTime.Now;

        public string VerifyId { get; set; } = string.Empty;
    }
}
