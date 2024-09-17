using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.ApplicantM.AppFamily
{
    public class App_ChildrenT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string App_VerifyId { get; set; } = string.Empty;
        public string App_ChildrenName { get; set; } = string.Empty;
        public string App_ChildrenOccupation { get; set; } = string.Empty;
    }
}
