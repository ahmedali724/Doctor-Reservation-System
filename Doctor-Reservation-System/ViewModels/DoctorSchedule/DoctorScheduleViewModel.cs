using System;
using System.ComponentModel.DataAnnotations;
using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.ViewModels.DoctorSchedule
{
    public class DoctorScheduleViewModel
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Day is required")]
        public DayOfWeek DayOfWeek { get; set; }

        [Required(ErrorMessage = "Start time is required")]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required")]
        [DataType(DataType.Time)]
        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Appointment duration is required")]
        [Range(5, 180, ErrorMessage = "Appointment duration must be between 5 and 180 minutes")]
        public int AppointmentDuration { get; set; }
    }
}
