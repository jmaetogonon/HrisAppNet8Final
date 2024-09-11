using System.ComponentModel.DataAnnotations;

namespace ShareLibrary.Models.UserM.DTO
{
    public class LoginDTO
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please provide user name")]
        public string? Username { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Please provide user password")]
        public string? Password { get; set; }
    }
}
