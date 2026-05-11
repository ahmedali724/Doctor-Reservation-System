using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Reservation_System.Repositories
{
    public class ScheduleRepository : GenericRepository<DoctorSchedule>, IScheduleRepository
    {
        private readonly AppDbContext _context;

        public ScheduleRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<DoctorSchedule>> GetSchedulesByDoctorIdAsync(int doctorId)
        {
            return await _context.DoctorSchedules
                .Where(s => s.DoctorId == doctorId)
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
                .ToListAsync();
        }

        public async Task<DoctorSchedule?> GetScheduleByIdAndDoctorIdAsync(int id, int doctorId)
        {
            return await _context.DoctorSchedules
                .FirstOrDefaultAsync(s => s.Id == id && s.DoctorId == doctorId);
        }

        
        public async Task<List<DoctorUnavailableDate>> GetUnavailableDatesByDoctorIdAsync(int doctorId)
        {
            return await _context.DoctorUnavailableDates
                .Where(u => u.DoctorId == doctorId)
                .ToListAsync();
        }
    }
}
