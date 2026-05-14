using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Microsoft.EntityFrameworkCore;
using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Microsoft.EntityFrameworkCore;
using Doctor_Reservation_System.Data;

public class PatientRepository : GenericRepository<Patient>, IPatientRepository
{
    private readonly AppDbContext _context;

    public PatientRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<Review>> GetPatientReviewsAsync(int patientId)
        => await _context.Reviews
            .Where(r => r.PatientId == patientId)
            .Include(r => r.Doctor)
            .ToListAsync();

    public async Task<List<Appointment>> GetPatientAppointmentsAsync(int patientId)
        => await _context.Appointments
            .Where(a => a.PatientId == patientId)
            .Include(a => a.Doctor)
            .ToListAsync();

    public async Task<List<Favorite>> GetPatientFavoritesAsync(int patientId)
        => await _context.Favorites
            .Where(f => f.PatientId == patientId)
            .Include(f => f.Doctor)
            .ToListAsync();

    public async Task<Patient> GetPatientWithUserAsync(string userId)
        => await _context.Patients
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);

    public async Task<List<Review>> GetPatientReviewsWithDoctorAsync(int patientId)
        => await _context.Reviews
            .Where(r => r.PatientId == patientId)
            .Include(r => r.Doctor)
                .ThenInclude(d => d.User)
            .Include(r => r.Doctor)
                .ThenInclude(d => d.Specialization)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<List<Favorite>> GetPatientFavoritesWithDoctorAsync(int patientId)
        => await _context.Favorites
            .Where(f => f.PatientId == patientId)
            .Include(f => f.Doctor)
                .ThenInclude(d => d.User)
            .Include(f => f.Doctor)
                .ThenInclude(d => d.Specialization)
            .Include(f => f.Doctor)
                .ThenInclude(d => d.Clinic)
            .ToListAsync();
}
