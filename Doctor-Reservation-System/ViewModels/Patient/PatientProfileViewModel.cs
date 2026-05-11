using Doctor_Reservation_System.Models;
using System.ComponentModel.DataAnnotations;

namespace Doctor_Reservation_System.ViewModels.Patient
{
    public class PatientProfileViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Blood type is required")]
        [Display(Name = "Blood Type")]
        public BloodType BloodType { get; set; }

        public ICollection<Appointment> Appointments { get; set; }
        public ICollection<Favorite> Favorites { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
    }
}