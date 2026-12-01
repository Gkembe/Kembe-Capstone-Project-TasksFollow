using System.ComponentModel.DataAnnotations;

namespace TasksFollow.Models
{
    public class ResetAdminPasswordViewModel
    {
        [Required(ErrorMessage = "Administrator ID is required.")]
        public string AdminId { get; set; } = "";

        public string AdminName { get; set; } = "";

        [Required(ErrorMessage = "New password is required.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = "";

        [Required(ErrorMessage = "Please confirm the new password.")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }
}