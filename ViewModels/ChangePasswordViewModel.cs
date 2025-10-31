using System.ComponentModel.DataAnnotations;

namespace UI_EXE.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "Password must be between {2} and {1} characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        [Compare("ConfirmNewPassword", ErrorMessage = "Password and confirmation password do not match.")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Comfirm New Password")]
        public string ConfirmNewPassword { get; set; }
    }
}
