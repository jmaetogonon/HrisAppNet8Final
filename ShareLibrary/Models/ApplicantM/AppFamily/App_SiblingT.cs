using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.ApplicantM.AppFamily
{
    public class App_SiblingT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string App_VerifyId { get; set; } = string.Empty;
        public string App_SiblingName { get; set; } = string.Empty;
        public string App_SiblingOccupation { get; set; } = string.Empty;
    }
}
