using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Reservation_System.Repositories
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> HasPatientReviewedDoctorAsync(int patientId, int doctorId)
        {
            return await _context.Reviews
                .AnyAsync(r => r.PatientId == patientId && r.DoctorId == doctorId);
        }
    }
}