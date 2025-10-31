using System.ComponentModel.DataAnnotations;

namespace UI_EXE.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "Password must be between {2} and {1} characters.")]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword", ErrorMessage = "Password and confirmation password do not match.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Comfirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
