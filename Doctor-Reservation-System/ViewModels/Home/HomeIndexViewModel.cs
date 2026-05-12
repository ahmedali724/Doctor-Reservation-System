using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.ViewModels.DoctorSearch;

namespace Doctor_Reservation_System.ViewModels.Home
{
    public class HomeIndexViewModel
    {
        public DoctorSearchViewModel Search { get; set; } = new();

        public List<Specialization> FeaturedSpecializations { get; set; } = new();

        public List<Doctor> TopDoctors { get; set; } = new();

        public int ApprovedDoctorsCount { get; set; }

        public int SpecializationsCount { get; set; }

        public int PatientsCount { get; set; }

        public int AppointmentsCount { get; set; }
    }
}
