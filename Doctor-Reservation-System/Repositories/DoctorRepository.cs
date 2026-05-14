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
        public async Task<List<Doctor>> SearchDoctorsAsync(
            int? specializationId,
            int? cityId,
            int? areaId,
            decimal? maxPrice,
            string? searchTerm)
        {
            var query = _context.Doctors
                .Where(d => d.IsApproved)
                .Include(d => d.User)
                .Include(d => d.Specialization)
                .Include(d => d.Clinic!)
                    .ThenInclude(c => c.City)
                .Include(d => d.Clinic!)
                    .ThenInclude(c => c.Area)
                .AsQueryable();

            if (specializationId.HasValue)
            {
                query = query.Where(d => d.SpecializationId == specializationId.Value);
            }

            if (cityId.HasValue)
            {
                query = query.Where(d => d.Clinic.CityId == cityId.Value);
            }

            if (areaId.HasValue)
            {
                query = query.Where(d => d.Clinic.AreaId == areaId.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(d => d.Fees <= maxPrice.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm;
                query = query.Where(d =>
                    (d.User != null && d.User.FullName != null && d.User.FullName.Contains(term)) ||
                    (d.Clinic != null && d.Clinic.Name != null && d.Clinic.Name.Contains(term)));
            }

            return await query.ToListAsync();
        }

        public async Task<Doctor?> GetDoctorByUserIdAsync(string userId)
        {
            return await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        => await _context.Doctors
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == id);
    }
}
