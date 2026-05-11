using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Reservation_System.Repositories
{
    public class UserDeletionService : IUserDeletionService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserDeletionService(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<bool> DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var doctorId = await _context.Doctors.Where(d => d.UserId == userId).Select(d => d.Id).FirstOrDefaultAsync();
            var patientId = await _context.Patients.Where(p => p.UserId == userId).Select(p => p.Id).FirstOrDefaultAsync();

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (doctorId != 0)
                {
                    await DeleteDoctorRelations(doctorId);
                }

                if (patientId != 0)
                {
                    await DeletePatientRelations(patientId);
                }

                // Delete notifications related to the user
                await _context.Notifications
                    .Where(n => n.UserId == userId)
                    .ExecuteDeleteAsync();

                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Identity Error: {errors}");
                }

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task DeleteDoctorRelations(int doctorId)
        {
            // Delete Payments related to doctor's appointments
            await _context.Payments
                .Where(p => p.Appointment.DoctorId == doctorId)
                .ExecuteDeleteAsync();

            await _context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .ExecuteDeleteAsync();

            await _context.Reviews
                .Where(r => r.DoctorId == doctorId)
                .ExecuteDeleteAsync();

            await _context.Favorites
                .Where(f => f.DoctorId == doctorId)
                .ExecuteDeleteAsync();

            await _context.DoctorSchedules
                .Where(ds => ds.DoctorId == doctorId)
                .ExecuteDeleteAsync();

            await _context.DoctorUnavailableDates
                .Where(dud => dud.DoctorId == doctorId)
                .ExecuteDeleteAsync();

            await _context.Doctors
                .Where(d => d.Id == doctorId)
                .ExecuteDeleteAsync();
        }

        private async Task DeletePatientRelations(int patientId)
        {
            // Delete Payments related to patient's appointments
            await _context.Payments
                .Where(p => p.Appointment.PatientId == patientId)
                .ExecuteDeleteAsync();

            await _context.Appointments
                .Where(a => a.PatientId == patientId)
                .ExecuteDeleteAsync();

            await _context.Reviews
                .Where(r => r.PatientId == patientId)
                .ExecuteDeleteAsync();

            await _context.Favorites
                .Where(f => f.PatientId == patientId)
                .ExecuteDeleteAsync();

            await _context.Patients
                .Where(p => p.Id == patientId)
                .ExecuteDeleteAsync();
        }
        public async Task<bool> DeleteDoctorAsync(int doctorId)
        {
            await DeleteDoctorRelations(doctorId);
            return true;
        }

        public async Task<bool> DeletePatientAsync(int patientId)
        {
            await DeletePatientRelations(patientId);
            return true;
        }
    }
}
