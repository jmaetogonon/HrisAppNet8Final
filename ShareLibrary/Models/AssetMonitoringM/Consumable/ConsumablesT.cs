using ShareLibrary.Models.AssetMasterDataM;
using ShareLibrary.Models.EmployeeM;
using ShareLibrary.Models.MasterDataM;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ShareLibrary.Models.ValidationsJm;

namespace ShareLibrary.Models.AssetMonitoringM.Consumable
{
    public class ConsumablesT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public string JMCode { get; set; } = string.Empty;
        public string AssetCode { get; set; } = string.Empty;
        public AssetTypesT? Type { get; set; }
        [IsZeroValidation]
        public int TypeId { get; set; } = 4;

        public AssetCategoryT? Category { get; set; }
        [IsZeroValidation]
        public int CategoryId { get; set; }

        public AssetSubCategoryT? SubCategory { get; set; }
        [IsZeroValidation]
        public int SubCategoryId { get; set; }

        public AssetSubCategory2T? SubCategory2 { get; set; }
        public int? SubCategory2Id { get; set; }

        public AreaT? Area { get; set; }
        [IsZeroValidation]
        public int AreaId { get; set; }

        public string Cons_Name { get; set; } = string.Empty;
        public string Cons_Desc { get; set; } = string.Empty;
        public string ProductID { get; set; } = string.Empty;

        public int Quantity { get; set; } = 0;
        public UOMT? UOM { get; set; }
        public int? UOMId { get; set; } = 1;

        public DateTime? PurchaseDate { get; set; }
        [Column(TypeName = "decimal(18,4)")]
        public decimal? PricePerUOM { get; set; }
        [Column(TypeName = "decimal(18,4)")]
        public decimal TotalPurchaseAmount { get; set; }


        public DateTime? DateCreated { get; set; } = DateTime.Now;
        public EmployeeT? CreatedBy { get; set; }
        public int CreatedById { get; set; }

    }
}
