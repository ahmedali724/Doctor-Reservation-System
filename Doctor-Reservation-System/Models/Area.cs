using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Doctor_Reservation_System.Models
{
    public class Area
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "City is required")]
        public int CityId { get; set; }

        [Required(ErrorMessage = "Area name is required")]
        [StringLength(100, ErrorMessage = "Area name cannot exceed 100 characters")]
        public string Name { get; set; }

        [ForeignKey("CityId")]
        public virtual City City { get; set; }

        public virtual ICollection<Clinic> Clinics { get; set; }
            = new HashSet<Clinic>();
    }
}
