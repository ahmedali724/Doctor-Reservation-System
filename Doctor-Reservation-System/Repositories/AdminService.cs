using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Reservation_System.Repositories
{
    public class AdminService : IAdminService
    {
        private readonly IDoctorRepository _doctorRepo;
        private readonly IPatientRepository _patientRepo;
        private readonly IGenericRepository<ApplicationUser> _userRepo;
        private readonly IGenericRepository<Specialization> _specRepo;
        private readonly IGenericRepository<Review> _reviewRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly Doctor_Reservation_System.Data.AppDbContext _context;

        public AdminService(
            IDoctorRepository doctorRepo,
            IGenericRepository<ApplicationUser> userRepo,
            IGenericRepository<Specialization> specRepo,
            IGenericRepository<Review> reviewRepo,
            IPatientRepository patientRepo,
            UserManager<ApplicationUser> userManager,
            Doctor_Reservation_System.Data.AppDbContext context)
        {
            _doctorRepo = doctorRepo;
            _patientRepo = patientRepo;
            _userRepo = userRepo;
            _specRepo = specRepo;
            _reviewRepo = reviewRepo;
            _userManager = userManager;
            _context = context;
        }

        public async Task<AdminDashboardVM> GetDashboardData()
        {
            var doctors = await _doctorRepo.GetAllAsync();
            var users = await _userRepo.GetAllAsync();
            var reviews = await _reviewRepo.GetAllAsync();

            var model = new AdminDashboardVM
            {
                TotalDoctors = doctors.Count,
                PendingDoctors = doctors.Count(d => !d.IsApproved),
                TotalUsers = users.Count,
                TotalReviews = reviews.Count
            };

            return model;
        }

        public async Task<ReportsVM> GetReportsData()
        {
            var totalAppointments = await _context.Appointments.CountAsync();
            var totalRevenue = await _context.Payments
                .Where(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Paid")
                .SumAsync(p => p.Amount);

            var mostBookedDoctors = await _context.Appointments
                .GroupBy(a => a.DoctorId)
                .Select(g => new
                {
                    DoctorId = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .Join(_context.Doctors.Include(d => d.User).Include(d => d.Specialization),
                      a => a.DoctorId,
                      d => d.Id,
                      (a, d) => new TopDoctorVM
                      {
                          DoctorName = d.User.FullName,
                          Specialization = d.Specialization.Name,
                          AppointmentCount = a.Count
                      })
                .ToListAsync();

            return new ReportsVM
            {
                TotalAppointments = totalAppointments,
                TotalRevenue = totalRevenue,
                MostBookedDoctors = mostBookedDoctors
            };
        }

        // ===== Doctors =====

        public async Task<List<Doctor>> GetPendingDoctors()
            => await _doctorRepo.GetPendingDoctorsAsync();

        public async Task ApproveDoctor(int doctorId)
        {
            var doctor = await _doctorRepo.GetByIdAsync(doctorId);
            doctor.IsApproved = true;

            _doctorRepo.Update(doctor);
            await _doctorRepo.SaveAsync();
        }

        public async Task RejectDoctor(int doctorId)
        {
            var doctor = await _doctorRepo.GetByIdAsync(doctorId);
            _doctorRepo.Delete(doctor);
            await _doctorRepo.SaveAsync();
        }

        public async Task DeleteDoctor(int doctorId)
        {
            var doctor = await _doctorRepo.GetByIdAsync(doctorId);
            _doctorRepo.Delete(doctor);
            await _doctorRepo.SaveAsync();
        }

        public async Task<List<Doctor>> GetAllDoctors()
    => await _doctorRepo.GetAllAsync();

        public async Task<Doctor> GetDoctorById(int id)
            => await _doctorRepo.GetByIdAsync(id);

        public async Task UpdateDoctor(Doctor doctor)
        {
            _doctorRepo.Update(doctor);
            await _doctorRepo.SaveAsync();
        }

        public async Task BlockDoctor(int doctorId)
        {
            var doctor = await _doctorRepo.GetByIdAsync(doctorId);
            doctor.IsApproved = false; // أو IsBlocked لو عندك
            _doctorRepo.Update(doctor);
            await _doctorRepo.SaveAsync();
        }
        // ===== Users =====

        public async Task<List<ApplicationUser>> GetUsers()
            => await _userRepo.GetAllAsync();

        public async Task ToggleUserStatus(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            user.LockoutEnabled = !user.LockoutEnabled;
            await _userManager.UpdateAsync(user);
        }

        public async Task<ApplicationUser> GetUserById(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task AssignRole(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);

            var roles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, roles);

            await _userManager.AddToRoleAsync(user, role);
        }

        // ===== Specializations =====

        public async Task<List<Specialization>> GetSpecializations()
            => await _context.Specializations.Include(s => s.Doctors).ToListAsync();

        public async Task AddSpecialization(Specialization spec)
        {
            await _specRepo.AddAsync(spec);
            await _specRepo.SaveAsync();
        }

        public async Task DeleteSpecialization(int id)
        {
            var spec = await _specRepo.GetByIdAsync(id);
            _specRepo.Delete(spec);
            await _specRepo.SaveAsync();
        }

        public async Task<Specialization> GetSpecializationById(int id)
    => await _specRepo.GetByIdAsync(id);

        public async Task UpdateSpecialization(Specialization spec)
        {
            _specRepo.Update(spec);
            await _specRepo.SaveAsync();
        }

        // ===== Reviews =====

        public async Task<List<Review>> GetReviews()
            => await _reviewRepo.GetAllAsync();

        public async Task DeleteReview(int id)
        {
            var review = await _reviewRepo.GetByIdAsync(id);
            _reviewRepo.Delete(review);
            await _reviewRepo.SaveAsync();
        }

        //public async Task HideReview(int reviewId)
        //{
        //    var review = await _reviewRepo.GetByIdAsync(reviewId);

        //    // بدل delete نخليها hidden (لو عندك property)
        //    review.Comment = "[Hidden by Admin]";

        //    _reviewRepo.Update(review);
        //    await _reviewRepo.SaveAsync();
        //}

        public async Task DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return;

            if (user.Patient != null)
                _patientRepo.Delete(user.Patient);

            if (user.Doctor != null)
                _doctorRepo.Delete(user.Doctor);

            await _userManager.DeleteAsync(user);
            await _userRepo.SaveAsync();
        }
    }
}
