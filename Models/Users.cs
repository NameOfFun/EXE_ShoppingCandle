using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace UI_EXE.Models
{
    public class Users : IdentityUser
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }
    }
}
