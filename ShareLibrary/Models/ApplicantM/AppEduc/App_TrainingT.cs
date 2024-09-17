using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.ApplicantM.AppEduc
{
    public class App_TrainingT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string? TrainingName { get; set; } = string.Empty;
        public string? SponsorSpeaker { get; set; } = string.Empty;
        public DateTime? TrainingDate { get; set; } = DateTime.Now;
        public string? Verify_Id { get; set; }
    }
}
