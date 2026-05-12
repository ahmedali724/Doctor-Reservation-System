using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.ViewModels.DoctorSearch
{
    public class DoctorSearchCardViewModel
    {
        public Doctor Doctor { get; set; } = null!;

        public bool HasAvailability { get; set; }

        public bool IsFavorite { get; set; }

        public bool ShowFavoriteAction { get; set; }
    }
}
