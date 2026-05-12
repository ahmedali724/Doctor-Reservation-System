using Doctor_Reservation_System.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Doctor_Reservation_System.ViewModels.Account
{
    public class RegisterDoctorViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Gender is required")]
        [Display(Name = "Gender")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Birth date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [Display(Name = "Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required")]
        [Display(Name = "Medical Specialization")]
        public int SpecializationId { get; set; }

        [Required(ErrorMessage = "Clinic is required")]
        [Display(Name = "Primary Clinic")]
        public int ClinicId { get; set; }

        [Required(ErrorMessage = "Years of experience is required")]
        [Range(0, 60, ErrorMessage = "Experience must be between 0 and 60 years")]
        [Display(Name = "Years of Experience")]
        public int ExperienceYears { get; set; }

        [Required(ErrorMessage = "Consultation fees are required")]
        [Range(1, 10000, ErrorMessage = "Fees must be between 1 and 10,000 EGP")]
        [Display(Name = "Consultation Fees (EGP)")]
        public decimal Fees { get; set; }

        [StringLength(2000, ErrorMessage = "About section cannot exceed 2000 characters")]
        [Display(Name = "Professional Bio")]
        public string? About { get; set; }

        [Required(ErrorMessage = "Medical license document is required")]
        [Display(Name = "Medical License Document")]
        public IFormFile? LicenseFile { get; set; }

        public IEnumerable<SelectListItem>? Specializations { get; set; }
        public IEnumerable<SelectListItem>? Clinics { get; set; }
    }
}
