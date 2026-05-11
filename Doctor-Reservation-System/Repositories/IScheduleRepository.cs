using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.Repositories
{
    public interface IScheduleRepository : IGenericRepository<DoctorSchedule>
    {
        Task<List<DoctorSchedule>> GetSchedulesByDoctorIdAsync(int doctorId);
        Task<DoctorSchedule?> GetScheduleByIdAndDoctorIdAsync(int id, int doctorId);
        Task<List<DoctorUnavailableDate>> GetUnavailableDatesByDoctorIdAsync(int doctorId);
    }
}
