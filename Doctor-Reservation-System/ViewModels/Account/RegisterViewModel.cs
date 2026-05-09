using Doctor_Reservation_System.Models;
using System.ComponentModel.DataAnnotations;

namespace Doctor_Reservation_System.ViewModels.Account
{
    public class RegisterViewModel
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        public Gender Gender { get; set; }

        public DateTime BirthDate { get; set; }

        public string Address { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; }
    }
}
