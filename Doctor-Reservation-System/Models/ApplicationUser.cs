using Microsoft.AspNetCore.Identity;

namespace Doctor_Reservation_System.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string Address { get; set; }
    }
}
