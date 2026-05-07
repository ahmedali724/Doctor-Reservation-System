using System.ComponentModel.DataAnnotations;

namespace Doctor_Reservation_System.ViewModels.Account
{
    public class ForgotPasswordViewModel
    {

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
