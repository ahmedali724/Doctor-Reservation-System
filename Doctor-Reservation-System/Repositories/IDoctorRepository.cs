using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.Repositories
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<List<Doctor>> GetPendingDoctorsAsync();
        Task<List<Doctor>> GetApprovedDoctorsAsync();
    }
}
