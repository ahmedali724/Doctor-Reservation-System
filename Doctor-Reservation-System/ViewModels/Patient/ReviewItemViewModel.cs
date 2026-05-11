namespace Doctor_Reservation_System.ViewModels.Patient
{
    public class ReviewItemViewModel
    {
        public int ReviewId { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public int Rate { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
