using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Doctor_Reservation_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Doctor_Reservation_System.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorAppointmentsController : Controller
    {
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IScheduleRepository _scheduleRepository;
        private readonly AppointmentSlotService _slotService;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IPatientRepository _patientRepository;

        public DoctorAppointmentsController(
            IAppointmentRepository appointmentRepository,
            UserManager<ApplicationUser> userManager,
            IScheduleRepository scheduleRepository,
            AppointmentSlotService slotService,
            IDoctorRepository doctorRepository,
            IPatientRepository patientRepository
            )
        {
            _appointmentRepo = appointmentRepository;
            _userManager = userManager;
            _scheduleRepository = scheduleRepository;
            _slotService = slotService;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
        }

        public async Task<IActionResult> DoctorAllAppointments()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            // Get doctor record linked to this user
            var doctor = await _doctorRepository.GetDoctorByUserIdAsync(user.Id);
            if (doctor == null) return NotFound("Doctor profile not found.");

            var appointments = await _appointmentRepo.GetAppointmentsByDoctorIdAsync(doctor.Id);
            return View(appointments);
        }

        // GET: Appointments/Details/5
        public async Task<IActionResult> AppointmentDetails(int? id)
        {
            if (id == null) return NotFound();
            var appointment = await _appointmentRepo.GetAppointmentDetailsAsync(id.Value);
            if (appointment == null) return NotFound();
            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmAppointment(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var appointment = await _appointmentRepo.GetAppointmentDetailsAsync(id);
            if (appointment == null) return NotFound();

            var doctor = await _doctorRepository.GetDoctorByUserIdAsync(user.Id);
            if (doctor == null || appointment.DoctorId != doctor.Id)
                return Forbid();

            if (appointment.Status != AppointmentStatus.Pending)
            {
                TempData["Error"] = "Only pending appointments can be confirmed.";
                return RedirectToAction("DoctorAllAppointments", new { Did = doctor.Id });
            }

            await _appointmentRepo.UpdateAppointmentStatusAsync(id, AppointmentStatus.Confirmed);

            TempData["Success"] = "Appointment confirmed.";
            return RedirectToAction("DoctorAllAppointments", new { Did = doctor.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectAppointment(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var appointment = await _appointmentRepo.GetAppointmentDetailsAsync(id);
            if (appointment == null) return NotFound();

            var doctor = await _doctorRepository.GetDoctorByUserIdAsync(user.Id);
            if (doctor == null || appointment.DoctorId != doctor.Id)
                return Forbid();

            if (appointment.Status != AppointmentStatus.Pending)
            {
                TempData["Error"] = "Only pending appointments can be rejected.";
                return RedirectToAction("DoctorAllAppointments", new { Did = doctor.Id });
            }

            await _appointmentRepo.UpdateAppointmentStatusAsync(id, AppointmentStatus.Rejected);

            TempData["Success"] = "Appointment rejected.";
            return RedirectToAction("DoctorAllAppointments", new { Did = doctor.Id });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteAppointment(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var appointment = await _appointmentRepo.GetAppointmentDetailsAsync(id);
            if (appointment == null) return NotFound();

            var doctor = await _doctorRepository.GetDoctorByUserIdAsync(user.Id);
            if (doctor == null || appointment.DoctorId != doctor.Id)
                return Forbid();

            if (appointment.Status != AppointmentStatus.Confirmed)
            {
                TempData["Error"] = "Only confirmed appointments can be marked as completed.";
                return RedirectToAction("DoctorAllAppointments", new { Did = doctor.Id });
            }

            // Appointment must have already occurred (date + end time must be in the past)
            var appointmentEndDateTime = appointment.AppointmentDate.Date.Add(appointment.EndTime);
            if (appointmentEndDateTime > DateTime.Now)
            {
                TempData["Error"] = "Cannot complete an appointment before it has finished. Please wait until after the appointment end time.";
                return RedirectToAction("DoctorAllAppointments", new { Did = doctor.Id });
            }

            await _appointmentRepo.UpdateAppointmentStatusAsync(id, AppointmentStatus.Completed);

            TempData["Success"] = "Appointment marked as completed.";
            return RedirectToAction("DoctorAllAppointments", new { Did = doctor.Id });
        }
    }
}
