using ShareLibrary.Models.StaticDataM;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.AnnouncementM
{
    public class AnnouncementT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string Ann_Code { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string Ann_Title { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please fill out this field.")]
        public string Ann_Desc { get; set; } = string.Empty;
        public StatusT? Status { get; set; }
        public int StatusId { get; set; } = 1;//FK

        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime? DateStart { get; set; } = DateTime.Now;
        [Required(ErrorMessage = "Please fill out this field.")]
        public DateTime? DateEnd { get; set; }
        public DateTime? DateCreated { get; set; } = DateTime.Now;
    }
}
