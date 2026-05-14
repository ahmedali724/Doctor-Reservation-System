using System.ComponentModel.DataAnnotations;
using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.ViewModels.Account
{
    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        public string Address { get; set; } = string.Empty;

        public BloodType? BloodType { get; set; }

        // Hidden: passed through the OAuth flow
        public string? ProviderKey { get; set; }
        public string? LoginProvider { get; set; }
    }
}
