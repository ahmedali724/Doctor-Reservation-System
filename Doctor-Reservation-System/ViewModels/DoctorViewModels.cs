using System.ComponentModel.DataAnnotations;
using Doctor_Reservation_System.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Doctor_Reservation_System.ViewModels
{
    public class DoctorProfileViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string SpecializationName { get; set; }
        public string ClinicName { get; set; }
        public string ClinicAddress { get; set; }
        public int ExperienceYears { get; set; }
        public decimal Fees { get; set; }
        public string? About { get; set; }
        public decimal Rating { get; set; }
        public bool IsApproved { get; set; }
        public string? LicenseFile { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class DoctorEditProfileViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Specialization is required")]
        [Display(Name = "Specialization")]
        public int SpecializationId { get; set; }

        [Required(ErrorMessage = "Clinic is required")]
        [Display(Name = "Clinic")]
        public int ClinicId { get; set; }

        [Range(0, 60, ErrorMessage = "Experience years must be between 0 and 60")]
        [Display(Name = "Years of Experience")]
        public int ExperienceYears { get; set; }

        [Required(ErrorMessage = "Fees are required")]
        [Range(1, 10000, ErrorMessage = "Fees must be between 1 and 10000")]
        [Display(Name = "Consultation Fees")]
        public decimal Fees { get; set; }

        [StringLength(2000, ErrorMessage = "About section cannot exceed 2000 characters")]
        [Display(Name = "About Me")]
        public string? About { get; set; }

        [Display(Name = "Update License Document")]
        public IFormFile? LicenseUpload { get; set; }
        public string? ExistingLicenseFile { get; set; }

        [Display(Name = "Profile Picture")]
        public IFormFile? ImageUpload { get; set; }
        public string? ExistingImageUrl { get; set; }

        public IEnumerable<SelectListItem>? Specializations { get; set; }
        public IEnumerable<SelectListItem>? Clinics { get; set; }
    }
}
