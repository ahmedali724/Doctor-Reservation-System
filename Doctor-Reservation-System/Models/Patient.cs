using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Doctor_Reservation_System.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [MaxLength(5, ErrorMessage ="Blood type cannot exceed 5 characters.")]
        public string? BloodType { get; set; }

        [MaxLength(100, ErrorMessage ="Address cannot exceed 100 characters.")]
        public string? Address { get; set; }

        public virtual ICollection<Appointment> Appointments { get; set; }
            = new HashSet<Appointment>();

        public virtual ICollection<Review> Reviews { get; set; }
            = new HashSet<Review>();

        public virtual ICollection<Favorite> Favorites { get; set; }
            = new HashSet<Favorite>();
    }
}
