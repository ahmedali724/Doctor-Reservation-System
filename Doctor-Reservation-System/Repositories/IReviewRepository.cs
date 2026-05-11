using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.Repositories
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<bool> HasPatientReviewedDoctorAsync(int patientId, int doctorId);
    }
}
