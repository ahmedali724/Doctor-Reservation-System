using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.ViewModels
{
    public class BookAppointmentViewModel
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public decimal Fees { get; set; }
        public string DoctorImage { get; set; }

        // Patient fills these in
        public DateTime SelectedDate { get; set; }
        public TimeSpan SelectedStartTime { get; set; }
        public string? Notes { get; set; }

        // Populated by controller — available dates the patient can pick
        public List<AvailableDateSlot> AvailableDates { get; set; } = new();

        // Add this one property to your existing BookAppointmentViewModel
        public int? ExistingAppointmentId { get; set; } // null = new booking, has value = reschedule
    }

    public class AvailableDateSlot
    {
        public DateTime Date { get; set; }
        public List<TimeSlot> TimeSlots { get; set; } = new();
    }

    public class TimeSlot
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsBooked { get; set; }

        public string Display =>
            $"{StartTime:hh\\:mm} – {EndTime:hh\\:mm}";
    }
}