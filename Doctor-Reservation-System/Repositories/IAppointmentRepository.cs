using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.Repositories
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<List<Appointment>> GetAppointmentsByDoctorIdAsync(int doctorId);
        Task<List<Appointment>> GetAppointmentsByPatientIdAsync(int patientId);
        Task<Appointment?> GetAppointmentDetailsAsync(int id);
    }
}
