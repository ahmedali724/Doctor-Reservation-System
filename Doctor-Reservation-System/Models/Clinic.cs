using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Doctor_Reservation_System.Models
{
    public class Clinic
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Clinic name is required")]
        [StringLength(150, ErrorMessage = "Clinic name cannot exceed 150 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "City is required")]
        public int CityId { get; set; }

        [Required(ErrorMessage = "Area is required")]
        public int AreaId { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(255, ErrorMessage = "Address cannot exceed 255 characters")]
        public string Address { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? PhoneNumber { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        [ForeignKey("CityId")]
        public virtual City City { get; set; }

        [ForeignKey("AreaId")]
        public virtual Area Area { get; set; }

        public virtual ICollection<Doctor> Doctors { get; set; }
            = new HashSet<Doctor>();
    }
}
