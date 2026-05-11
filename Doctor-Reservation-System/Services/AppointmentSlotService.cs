using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Doctor_Reservation_System.ViewModels;

namespace Doctor_Reservation_System.Services
{
    public class AppointmentSlotService
    {
        private readonly IScheduleRepository _scheduleRepo;
        private readonly IAppointmentRepository _appointmentRepo;

        public AppointmentSlotService(
            IScheduleRepository scheduleRepo,
            IAppointmentRepository appointmentRepo)
        {
            _scheduleRepo = scheduleRepo;
            _appointmentRepo = appointmentRepo;
        }

        /// <summary>
        /// Builds all available dates + time slots for a doctor
        /// for the next [lookAheadDays] days, excluding:
        ///   - Past dates
        ///   - Doctor's unavailable dates
        ///   - Already-booked slots
        /// </summary>
        public async Task<List<AvailableDateSlot>> GetAvailableSlotsAsync(
            int doctorId,
            int lookAheadDays = 30,
            int? excludeAppointmentId = null)
        {
            var schedules = await _scheduleRepo.GetSchedulesByDoctorIdAsync(doctorId);
            var unavailableDates = await _scheduleRepo.GetUnavailableDatesByDoctorIdAsync(doctorId);

            var unavailableDateSet = unavailableDates
                .Select(u => u.Date.Date)
                .ToHashSet();

            var result = new List<AvailableDateSlot>();

            var today = DateTime.Today;

            for (int i = 0; i <= lookAheadDays; i++)
            {
                var date = today.AddDays(i);

                // Skip if doctor marked this date unavailable
                if (unavailableDateSet.Contains(date.Date))
                    continue;

                // Find schedule entry for this day of week
                var dayOfWeek = date.DayOfWeek; // e.g. DayOfWeek.Monday
                var schedule = schedules.FirstOrDefault(s =>
                    s.DayOfWeek == dayOfWeek); // day

                if (schedule == null)
                    continue; // Doctor doesn't work this day

                // Generate time slots from schedule
                var slots = GenerateSlots(schedule);

                // Get already-booked slots for this date
                var bookedAppointments = await _appointmentRepo
                    .GetAppointmentsByDoctorAndDateAsync(doctorId, date);

                var bookedStartTimes = bookedAppointments
                    .Select(a => a.StartTime)
                    .ToHashSet();

                // Mark each slot as booked or available
                foreach (var slot in slots)
                {
                    slot.IsBooked = bookedStartTimes.Contains(slot.StartTime);
                }

                // Only add dates that have at least 1 free slot
                var hasAnyFreeSlot = slots.Any(s => !s.IsBooked);
                if (hasAnyFreeSlot)
                {
                    result.Add(new AvailableDateSlot
                    {
                        Date = date,
                        TimeSlots = slots
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// Splits a DoctorSchedule into individual TimeSlot objects
        /// based on AppointmentDuration (in minutes).
        /// </summary>
        private List<TimeSlot> GenerateSlots(DoctorSchedule schedule)
        {
            var slots = new List<TimeSlot>();
            var duration = TimeSpan.FromMinutes(schedule.AppointmentDuration);
            var current = schedule.StartTime;

            while (current + duration <= schedule.EndTime)
            {
                slots.Add(new TimeSlot
                {
                    StartTime = current,
                    EndTime = current + duration
                });
                current += duration;
            }

            return slots;
        }
    }
}