using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.MasterDataM
{
    public class PositionTechSkillT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string PosCode { get; set; } = string.Empty;
        public string SkillName { get; set; } = string.Empty;
        public string VerifyId { get; set; } = string.Empty;

    }
}
