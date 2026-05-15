using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Reservation_System.Repositories
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {
        private readonly AppDbContext _context;

        public AppointmentRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Appointment>> GetAppointmentsByDoctorIdAsync(int doctorId)
        {
            return await _context.Appointments
                .Include(a => a.Patient)
                .ThenInclude(p => p.User)
                .Where(a => a.DoctorId == doctorId)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetAppointmentsByPatientIdAsync(int patientId)
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .ThenInclude(d => d.User)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<Appointment?> GetAppointmentDetailsAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .ThenInclude(d => d.User)
                .Include(a => a.Patient)
                .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(a => a.Id == id);
        }




        public async Task<List<Appointment>> GetAppointmentsByDoctorAndDateAsync(int doctorId, DateTime date)
        {
            return await _context.Appointments
                .Where(a => a.DoctorId == doctorId
                         && a.AppointmentDate.Date == date.Date
                         && a.Status != AppointmentStatus.Cancelled
                         && a.Status != AppointmentStatus.Rejected)
                .ToListAsync();
        }

        public async Task<bool> IsSlotAlreadyBookedAsync(int doctorId, DateTime date, TimeSpan startTime)
        {
            return await _context.Appointments
                .AnyAsync(a => a.DoctorId == doctorId
                            && a.AppointmentDate.Date == date.Date
                            && a.StartTime == startTime
                            && a.Status != AppointmentStatus.Cancelled
                            && a.Status != AppointmentStatus.Rejected);
        }

        public async Task CreateAppointmentAsync(Appointment appointment)
        {
            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();
        }




        public async Task UpdateAppointmentStatusAsync(int appointmentId, AppointmentStatus status)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment == null) return;
            appointment.Status = status;

            if (status == AppointmentStatus.Cancelled || status == AppointmentStatus.Rejected)
            {
                _context.Appointments.Remove(appointment);
            }
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAppointmentAsync(Appointment appointment)
        {
            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync();
        }

        public async Task ConfirmAppointmentAsync(int appointmentId)
        {
            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment != null)
            {
                appointment.Status = AppointmentStatus.Confirmed;
                _context.Appointments.Update(appointment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Appointment?> GetAppointmentWithPaymentAsync(int appointmentId)
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .ThenInclude(d => d.User)
                .Include(a => a.Patient)
                .ThenInclude(p => p.User)
                .Include(a => a.Payment)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);
        }

        // Updated to support excludeAppointmentId for reschedule
        public async Task<bool> IsSlotAlreadyBookedAsync(
            int doctorId, DateTime date, TimeSpan startTime, int? excludeAppointmentId = null)
        {
            return await _context.Appointments
                .AnyAsync(a => a.DoctorId == doctorId
                            && a.AppointmentDate.Date == date.Date
                            && a.StartTime == startTime
                            && a.Status != AppointmentStatus.Cancelled
                            && a.Status != AppointmentStatus.Rejected
                            && (excludeAppointmentId == null || a.Id != excludeAppointmentId));
        }
    }
}
