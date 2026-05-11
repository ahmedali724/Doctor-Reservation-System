using System.ComponentModel.DataAnnotations;

namespace Doctor_Reservation_System.ViewModels.Patient
{
    public class AddReviewViewModel
    {
        public int DoctorId { get; set; }
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Please select a rating")]
        [Range(1, 5, ErrorMessage = "Rate must be between 1 and 5")]
        public int Rate { get; set; }

        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters")]
        public string? Comment { get; set; }
    }
}
