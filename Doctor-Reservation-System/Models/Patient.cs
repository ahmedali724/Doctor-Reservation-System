using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Doctor_Reservation_System.Models
{
    public class Patient
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        [Required(ErrorMessage = "Blood type is required")]
        [EnumDataType(typeof(BloodType))]
        public BloodType BloodType { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        public virtual ICollection<Appointment> Appointments { get; set; }
            = new HashSet<Appointment>();

        public virtual ICollection<Review> Reviews { get; set; }
            = new HashSet<Review>();

        public virtual ICollection<Favorite> Favorites { get; set; }
            = new HashSet<Favorite>();

        public virtual ICollection<Payment> Payments { get; set; }
            = new HashSet<Payment>();
    }
}
