using System.ComponentModel.DataAnnotations;

namespace ShareLibrary.Models.UserM.DTO
{
    public class ChangePasswordDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "This field is required.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "This field is required.")]
        [Compare("NewPassword", ErrorMessage = "The passwords do not match.")]
        public string RepeatNewPassword { get; set; } = string.Empty;
    }
}