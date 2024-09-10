using ShareLibrary.Models.EmployeeM;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.UserM.AuditLogM
{
    public class AuditlogsT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public EmployeeT? EmployeeUSer { get; set; } //FK
        public int EmployeeUserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Module { get; set; } = string.Empty;
        public DateTime? Date { get; set; } = DateTime.Now;
    }
}
