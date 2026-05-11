using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.Repositories
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<List<Doctor>> GetPendingDoctorsAsync();
        Task<List<Doctor>> GetApprovedDoctorsAsync();
        Task<List<Doctor>> SearchDoctorsAsync(int? specializationId, int? areaId, int? cityId, decimal? maxPrice, string? searchTerm);
        Task<Doctor?> GetDoctorByUserIdAsync(string userId);

        Task<Doctor?> GetDoctorByIdAsync(int id);
    }
}
