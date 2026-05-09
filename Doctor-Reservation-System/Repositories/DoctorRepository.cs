using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Reservation_System.Repositories
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly AppDbContext _context;

        public DoctorRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Doctor>> GetPendingDoctorsAsync()
        {
            return await _context.Doctors
                .Where(d => !d.IsApproved)
                .Include(d => d.User)
                .Include(d => d.Specialization)
                .Include(d => d.Clinic)
                .ToListAsync();
        }

        public async Task<List<Doctor>> GetApprovedDoctorsAsync()
        {
            return await _context.Doctors
                .Where(d => d.IsApproved)
                .Include(d => d.Specialization)
                .ToListAsync();
        }

        public async Task<List<Doctor>> GetAllAsync()
        {
            // Custom query with full includes
            return await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Specialization)
                .Include(d => d.Clinic)
                .ToListAsync();
        }

        public async Task<Doctor> GetByIdAsync(int id)
        {
            // Custom query for details
            return await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Specialization)
                .Include(d => d.Clinic)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}
