using System.ComponentModel.DataAnnotations;

namespace Doctor_Reservation_System.Models
{
    public class Specialization
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Specialization name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }

        public string? Image { get; set; }

        public virtual ICollection<Doctor> Doctors { get; set; }
            = new HashSet<Doctor>();
    }
}
