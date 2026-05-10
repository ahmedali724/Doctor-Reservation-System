using System.ComponentModel.DataAnnotations;

namespace Doctor_Reservation_System.Models
{
    public class City
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "City name is required")]
        [StringLength(100, ErrorMessage = "City name cannot exceed 100 characters")]
        public string Name { get; set; }

        public virtual ICollection<Clinic> Clinics { get; set; }
            = new HashSet<Clinic>();

        public virtual ICollection<Area> Areas { get; set; }
            = new HashSet<Area>();
    }
}
