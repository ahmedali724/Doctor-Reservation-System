using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.Repositories
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<List<Appointment>> GetAppointmentsByDoctorIdAsync(int doctorId);
        Task<List<Appointment>> GetAppointmentsByPatientIdAsync(int patientId);
        Task<Appointment?> GetAppointmentDetailsAsync(int id);

        Task<List<Appointment>> GetAppointmentsByDoctorAndDateAsync(int doctorId, DateTime date);
        Task<bool> IsSlotAlreadyBookedAsync(int doctorId, DateTime date, TimeSpan startTime);
        Task CreateAppointmentAsync(Appointment appointment);
        Task UpdateAppointmentStatusAsync(int appointmentId, AppointmentStatus status);
        Task UpdateAppointmentAsync(Appointment appointment);
        Task ConfirmAppointmentAsync(int appointmentId);
        Task<Appointment?> GetAppointmentWithPaymentAsync(int appointmentId);
        Task<bool> IsSlotAlreadyBookedAsync(int doctorId, DateTime date, TimeSpan startTime, int? excludeAppointmentId = null);
    }
}
