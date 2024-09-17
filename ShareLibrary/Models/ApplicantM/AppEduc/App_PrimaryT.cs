using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShareLibrary.Models.ApplicantM.AppEduc
{
    public class App_PrimaryT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        // public string PrimaryId { get; set; } = string.Empty;
        public string Verify_Id { get; set; } = string.Empty;

        //primary
        public string PriSchoolName { get; set; } = string.Empty;
        public string PriSchoolLoc { get; set; } = string.Empty;
        public string PriAward { get; set; } = string.Empty;
        public string PriSchoolYear { get; set; } = string.Empty;
    }
}
