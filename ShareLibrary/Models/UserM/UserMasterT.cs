using ShareLibrary.Models.EmployeeM;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShareLibrary.Models.UserM
{
    public class UserMasterT
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }

        public EmployeeT? Employee { get; set; }
        public int EmployeeId { get; set; }
        public string Emp_VerifyId { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = "p@ssw0rd";

        public string UserStatus { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public byte[]? PasswordHash { get; set; }
        public byte[]? PasswordSalt { get; set; }
        public string LoginStatus { get; set; } = "Inactive";
        public string ReferralCode { get; set; } = string.Empty;

        public int IsUsernameUpdated { get; set; }
    }
}
