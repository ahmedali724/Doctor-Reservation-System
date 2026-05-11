using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.Repositories
{
    public interface IPatientRepository: IGenericRepository<Patient>
    {
using Doctor_Reservation_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Reservation_System.Repositories
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        Task<List<Review>> GetPatientReviewsAsync(int patientId);
        Task<List<Appointment>> GetPatientAppointmentsAsync(int patientId);
        Task<List<Favorite>> GetPatientFavoritesAsync(int patientId);
        Task<Patient> GetPatientWithUserAsync(string userId);
        Task<List<Favorite>> GetPatientFavoritesWithDoctorAsync(int patientId);
        Task<List<Review>> GetPatientReviewsWithDoctorAsync(int patientId);

    }
}
