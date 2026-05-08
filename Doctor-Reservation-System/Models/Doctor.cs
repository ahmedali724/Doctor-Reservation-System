using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Doctor_Reservation_System.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Specialization is required")]
        public int SpecializationId { get; set; }

        [Required(ErrorMessage = "Clinic is required")]
        public int ClinicId { get; set; }

        [Range(0, 60, ErrorMessage = "Experience years must be between 0 and 60")]
        public int ExperienceYears { get; set; }

        [Required(ErrorMessage = "Fees are required")]
        [Range(1, 10000, ErrorMessage = "Fees must be between 1 and 10000")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Fees { get; set; }

        [StringLength(2000, ErrorMessage = "About section cannot exceed 2000 characters")]
        public string? About { get; set; }

        [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5")]
        [Column(TypeName = "decimal(2,1)")]
        public decimal Rating { get; set; } = 0;

        public string? LicenseFile { get; set; }

        public bool IsApproved { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("SpecializationId")]
        public virtual Specialization Specialization { get; set; }

        [ForeignKey("ClinicId")]
        public virtual Clinic Clinic { get; set; }

        public virtual ICollection<Appointment> Appointments { get; set; }
            = new HashSet<Appointment>();

        public virtual ICollection<Review> Reviews { get; set; }
            = new HashSet<Review>();

        public virtual ICollection<DoctorSchedule> DoctorSchedules { get; set; }
            = new HashSet<DoctorSchedule>();

        public virtual ICollection<DoctorUnavailableDate> DoctorUnavailableDates { get; set; }
            = new HashSet<DoctorUnavailableDate>();

        public virtual ICollection<Favorite> Favorites { get; set; }
            = new HashSet<Favorite>();
    }
}
