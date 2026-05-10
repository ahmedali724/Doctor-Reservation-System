using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Doctor_Reservation_System.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Appointment is required")]
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(1, 100000, ErrorMessage = "Amount must be between 1 and 100000")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment method is required")]
        [StringLength(50, ErrorMessage = "Payment method cannot exceed 50 characters")]
        public string PaymentMethod { get; set; }

        [Required(ErrorMessage = "Payment status is required")]
        [StringLength(50, ErrorMessage = "Payment status cannot exceed 50 characters")]
        public string PaymentStatus { get; set; }

        [StringLength(255, ErrorMessage = "Transaction ID cannot exceed 255 characters")]
        public string? TransactionId { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Paid At")]
        public DateTime? PaidAt { get; set; }

        [ForeignKey("AppointmentId")]
        public virtual Appointment Appointment { get; set; }
    }
}
