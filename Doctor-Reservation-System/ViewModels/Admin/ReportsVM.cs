namespace Doctor_Reservation_System.ViewModels.Admin
{
    public class ReportsVM
    {
        public int TotalAppointments { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<TopDoctorVM> MostBookedDoctors { get; set; } = new List<TopDoctorVM>();
    }

    public class TopDoctorVM
    {
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public int AppointmentCount { get; set; }
    }
}
