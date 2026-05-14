using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Doctor_Reservation_System.Services;
using Doctor_Reservation_System.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Doctor_Reservation_System.Controllers
{
    [Authorize(Roles = "Patient")]
    public class PatientAppointmentsController : Controller
    {
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IScheduleRepository _scheduleRepository;
        private readonly AppointmentSlotService _slotService;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IPatientRepository _patientRepository;

        public PatientAppointmentsController(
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

        // GET: Appointments
        public async Task<IActionResult> PatientAllAppointments()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            // Get patient record linked to this user
            var patient = await _patientRepository.GetPatientWithUserAsync(user.Id);
            if (patient == null) return NotFound("Patient profile not found.");

            var appointments = await _appointmentRepo.GetAppointmentsByPatientIdAsync(patient.Id);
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

        // ─────────────────────────────────────────────────────────
        // GET: Appointments/BookAppointment?Did=3
        // ─────────────────────────────────────────────────────────
        public async Task<IActionResult> BookAppointment(int Did)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            // Load doctor info for display
            var doctor = await _doctorRepository.GetDoctorByIdAsync(Did);
            if (doctor == null) return NotFound("Doctor not found.");

            // Build available slots (next 30 days, excluding booked/unavailable)
            var availableSlots = await _slotService.GetAvailableSlotsAsync(Did, lookAheadDays: 30);

            var vm = new BookAppointmentViewModel
            {
                DoctorId = Did,
                DoctorName = doctor.User.FullName,
                Specialization = doctor.Specialization?.Name,
                Fees = doctor.Fees,
                // we have no image in AspNetUsers so if we add it we can uncomment this line and add the image to the user model
                //DoctorImage = doctor.User.Image,
                AvailableDates = availableSlots
            };

            return View(vm);
        }

        // ─────────────────────────────────────────────────────────
        // POST: Appointments/BookAppointment
        // ─────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAppointment(BookAppointmentViewModel vm)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var patient = await _patientRepository.GetPatientWithUserAsync(user.Id);
            if (patient == null) return NotFound("Patient record not found.");

            // ── Double-booking guard ──────────────────────────────
            bool alreadyBooked = await _appointmentRepo.IsSlotAlreadyBookedAsync(
                vm.DoctorId, vm.SelectedDate, vm.SelectedStartTime);

            if (alreadyBooked)
            {
                // Reload available slots so patient can pick another
                var freshSlots = await _slotService.GetAvailableSlotsAsync(vm.DoctorId);
                vm.AvailableDates = freshSlots;

                ModelState.AddModelError("",
                    "Sorry, this slot was just booked by someone else. Please choose another time.");
                return View(vm);
            }

            // ── Past-date guard ───────────────────────────────────
            if (vm.SelectedDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("", "You cannot book a past date.");
                var freshSlots = await _slotService.GetAvailableSlotsAsync(vm.DoctorId);
                vm.AvailableDates = freshSlots;
                return View(vm);
            }

            // ── Get matching schedule for EndTime calculation ─────
            var schedules = await _scheduleRepository.GetSchedulesByDoctorIdAsync(vm.DoctorId);
            var daySchedule = schedules.FirstOrDefault(s =>
                s.DayOfWeek == vm.SelectedDate.DayOfWeek);

            if (daySchedule == null)
            {
                ModelState.AddModelError("", "No schedule found for the selected day.");
                var freshSlots = await _slotService.GetAvailableSlotsAsync(vm.DoctorId);
                vm.AvailableDates = freshSlots;
                return View(vm);
            }

            var endTime = vm.SelectedStartTime +
                          TimeSpan.FromMinutes(daySchedule.AppointmentDuration);

            // ── Create the appointment ────────────────────────────
            var appointment = new Appointment
            {
                DoctorId = vm.DoctorId,
                PatientId = patient.Id,
                AppointmentDate = vm.SelectedDate,
                StartTime = vm.SelectedStartTime,
                EndTime = endTime,
                Status = AppointmentStatus.Pending,
                Notes = vm.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _appointmentRepo.CreateAppointmentAsync(appointment);

            var doctor = await _doctorRepository.GetDoctorByIdAsync(vm.DoctorId);
            var doctorEmail = doctor.User.Email;

            await BookingEmailService.SendBookingEmail(doctorEmail, user.FullName, appointment.AppointmentDate.ToShortDateString() + " at " + appointment.StartTime.ToString());

            TempData["Success"] = "Appointment booked successfully! Awaiting confirmation.";
            return RedirectToAction("PatientAllAppointments",
                new { Pid = patient.Id });
        }


        //////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////
        // ─────────────────────────────────────────────────────────
        // PATIENT: Cancel Appointment
        // ─────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var appointment = await _appointmentRepo.GetAppointmentDetailsAsync(id);
            if (appointment == null) return NotFound();

            var patient = await _patientRepository.GetPatientWithUserAsync(user.Id);
            if (patient == null || appointment.PatientId != patient.Id)
                return Forbid(); // Patient can only cancel their own

            // Only Pending or Confirmed can be cancelled
            if (appointment.Status == AppointmentStatus.Completed ||
                appointment.Status == AppointmentStatus.Cancelled ||
                appointment.Status == AppointmentStatus.Rejected)
            {
                TempData["Error"] = $"Cannot cancel an appointment that is already {appointment.Status}.";
                return RedirectToAction("PatientAllAppointments", new { Pid = patient.Id });
            }

            // Cannot cancel past appointments
            if (appointment.AppointmentDate.Date < DateTime.Today)
            {
                TempData["Error"] = "Cannot cancel a past appointment.";
                return RedirectToAction("PatientAllAppointments", new { Pid = patient.Id });
            }

            await _appointmentRepo.UpdateAppointmentStatusAsync(id, AppointmentStatus.Cancelled);

            TempData["Success"] = "Appointment cancelled successfully.";
            return RedirectToAction("PatientAllAppointments", new { Pid = patient.Id });
        }

        // ─────────────────────────────────────────────────────────
        // PATIENT: GET Reschedule — show available slots again
        // ─────────────────────────────────────────────────────────
        public async Task<IActionResult> RescheduleAppointment(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var appointment = await _appointmentRepo.GetAppointmentDetailsAsync(id);
            if (appointment == null) return NotFound();

            var patient = await _patientRepository.GetPatientWithUserAsync(user.Id);
            if (patient == null || appointment.PatientId != patient.Id)
                return Forbid();

            // Only Pending or Confirmed can be rescheduled
            if (appointment.Status == AppointmentStatus.Completed ||
                appointment.Status == AppointmentStatus.Cancelled ||
                appointment.Status == AppointmentStatus.Rejected)
            {
                TempData["Error"] = $"Cannot reschedule an appointment that is {appointment.Status}.";
                return RedirectToAction("PatientAllAppointments", new { Pid = patient.Id });
            }

            var doctor = await _doctorRepository.GetDoctorByIdAsync(appointment.DoctorId);
            if (doctor == null) return NotFound();

            // Get fresh slots excluding the current appointment's slot
            var availableSlots = await _slotService.GetAvailableSlotsAsync(
                appointment.DoctorId,
                lookAheadDays: 30,
                excludeAppointmentId: id); // exclude current so it shows as free

            var vm = new BookAppointmentViewModel
            {
                DoctorId = appointment.DoctorId,
                DoctorName = doctor.User.FullName,
                Specialization = doctor.Specialization?.Name,
                Fees = doctor.Fees,
                AvailableDates = availableSlots,
                ExistingAppointmentId = id  // tell the view this is a reschedule
            };

            return View(vm);
        }

        // ─────────────────────────────────────────────────────────
        // PATIENT: POST Reschedule — save new date/time
        // ─────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RescheduleAppointment(BookAppointmentViewModel vm)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var patient = await _patientRepository.GetPatientWithUserAsync(user.Id);
            if (patient == null) return NotFound();

            var appointment = await _appointmentRepo.GetAppointmentDetailsAsync(vm.ExistingAppointmentId!.Value);
            if (appointment == null || appointment.PatientId != patient.Id)
                return Forbid();

            // Past-date guard
            if (vm.SelectedDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("", "You cannot reschedule to a past date.");
                vm.AvailableDates = await _slotService.GetAvailableSlotsAsync(vm.DoctorId, excludeAppointmentId: vm.ExistingAppointmentId);
                return View(vm);
            }

            // Double-booking guard (exclude current appointment itself)
            bool alreadyBooked = await _appointmentRepo.IsSlotAlreadyBookedAsync(
                vm.DoctorId, vm.SelectedDate, vm.SelectedStartTime,
                excludeAppointmentId: vm.ExistingAppointmentId);

            if (alreadyBooked)
            {
                ModelState.AddModelError("", "That slot was just taken. Please choose another.");
                vm.AvailableDates = await _slotService.GetAvailableSlotsAsync(vm.DoctorId, excludeAppointmentId: vm.ExistingAppointmentId);
                return View(vm);
            }

            // Calculate EndTime
            var schedules = await _scheduleRepository.GetSchedulesByDoctorIdAsync(vm.DoctorId);
            var daySchedule = schedules.FirstOrDefault(s =>
                s.DayOfWeek == vm.SelectedDate.DayOfWeek);

            if (daySchedule == null)
            {
                ModelState.AddModelError("", "No schedule found for the selected day.");
                vm.AvailableDates = await _slotService.GetAvailableSlotsAsync(vm.DoctorId, excludeAppointmentId: vm.ExistingAppointmentId);
                return View(vm);
            }

            var endTime = vm.SelectedStartTime + TimeSpan.FromMinutes(daySchedule.AppointmentDuration);

            // Update the existing appointment
            appointment.AppointmentDate = vm.SelectedDate;
            appointment.StartTime = vm.SelectedStartTime;
            appointment.EndTime = endTime;
            appointment.Status = AppointmentStatus.Pending; // reset to Pending after reschedule
            appointment.Notes = vm.Notes;

            await _appointmentRepo.UpdateAppointmentAsync(appointment);

            TempData["Success"] = "Appointment rescheduled successfully! Awaiting confirmation.";
            return RedirectToAction("PatientAllAppointments", new { Pid = patient.Id });
        }    
    }
}