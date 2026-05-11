using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.ViewModels.Admin;

namespace Doctor_Reservation_System.Repositories
{
    public interface IAdminService
    {
        Task<List<Doctor>> GetPendingDoctors();
        Task ApproveDoctor(int doctorId);
        Task RejectDoctor(int doctorId);
        //Task DeleteDoctor(int doctorId);

        Task<List<ApplicationUser>> GetUsers();
        Task ToggleUserStatus(string userId);
        Task DeleteUser(string userId);

        Task<List<Specialization>> GetSpecializations();
        Task AddSpecialization(Specialization spec);
        Task DeleteSpecialization(int id);

        Task<List<Review>> GetReviews();
        Task DeleteReview(int id);

        Task<AdminDashboardVM> GetDashboardData();
        Task<ReportsVM> GetReportsData();
        Task<List<Doctor>> GetAllDoctors();
        Task<Doctor> GetDoctorById(int id);
        Task UpdateDoctor(Doctor doctor);
        //Task BlockDoctor(int doctorId); // ??

        Task<ApplicationUser> GetUserById(string id);
        Task AssignRole(string userId, string role);

        Task<Specialization> GetSpecializationById(int id);
        Task UpdateSpecialization(Specialization spec);

        //Task HideReview(int reviewId);
    }
}
