using Doctor_Reservation_System.Models;
using System.ComponentModel.DataAnnotations;

namespace Doctor_Reservation_System.ViewModels.Patient
{
    public class PatientEditViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        [Required]
        [Display(Name = "Blood Type")]
        public BloodType BloodType { get; set; }
    }
}