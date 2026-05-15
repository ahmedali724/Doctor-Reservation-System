using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Doctor_Reservation_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

namespace Doctor_Reservation_System.Controllers
{
    [Authorize(Roles = "Patient")]
    public class PaymentController : Controller
    {
        private readonly IStripeService _stripeService;
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IPatientRepository _patientRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(
            IStripeService stripeService,
            IAppointmentRepository appointmentRepository,
            IDoctorRepository doctorRepository,
            IPatientRepository patientRepository,
            UserManager<ApplicationUser> userManager,
            AppDbContext context,
            EmailService emailService,
            ILogger<PaymentController> logger)
        {
            _stripeService = stripeService;
            _appointmentRepo = appointmentRepository;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
            _userManager = userManager;
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        /// <summary>
        /// GET: Show payment page with Stripe checkout session
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Checkout(int appointmentId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var appointment = await _appointmentRepo.GetAppointmentDetailsAsync(appointmentId);
            if (appointment == null)
            {
                TempData["Error"] = "Appointment not found.";
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");
            }

            var patient = await _patientRepository.GetPatientWithUserAsync(user.Id);
            if (patient == null || appointment.PatientId != patient.Id)
                return Forbid();

            if (appointment.Payment != null && appointment.Payment.PaymentStatus == "Completed")
            {
                TempData["Error"] = "This appointment has already been paid for.";
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");
            }

            try
            {
                var doctor = appointment.Doctor;
                var session = await _stripeService.CreateCheckoutSessionAsync(
                    appointmentId,
                    patient.Id,
                    doctor.Id,
                    doctor.Fees,
                    user.Email
                );

                return Redirect(session.Url);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating checkout session: {ex.Message}");
                TempData["Error"] = "Error processing payment. Please try again.";
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");
            }
        }

        /// <summary>
        /// GET: Payment success - confirms payment and updates appointment status
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Success(string session_id)
        {
            if (string.IsNullOrEmpty(session_id))
            {
                TempData["Error"] = "Invalid session.";
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) return RedirectToAction("Login", "Account");

                var patient = await _patientRepository.GetPatientWithUserAsync(user.Id);
                if (patient == null) return NotFound("Patient not found.");

                // Get the Stripe session to extract appointment details
                var service = new Stripe.Checkout.SessionService();
                var session = await service.GetAsync(session_id);

                if (session?.PaymentStatus != "paid")
                {
                    TempData["Error"] = "Payment was not completed. Please try again.";
                    return RedirectToAction("PatientAllAppointments", "PatientAppointments");
                }

                // Extract metadata
                if (!session.Metadata.ContainsKey("appointmentId"))
                {
                    TempData["Error"] = "Invalid session metadata.";
                    return RedirectToAction("PatientAllAppointments", "PatientAppointments");
                }

                int appointmentId = int.Parse(session.Metadata["appointmentId"]);
                var appointment = await _appointmentRepo.GetAppointmentDetailsAsync(appointmentId);

                if (appointment == null)
                {
                    TempData["Error"] = "Appointment not found.";
                    return RedirectToAction("PatientAllAppointments", "PatientAppointments");
                }

                if (appointment.PatientId != patient.Id)
                    return Forbid();

                // Check if payment already exists and is confirmed
                var existingPayment = await _context.Payments
                    .FirstOrDefaultAsync(p => p.AppointmentId == appointmentId && p.PaymentStatus == "Completed");

                if (existingPayment != null)
                {
                    TempData["Warning"] = "This appointment has already been paid for.";
                    return RedirectToAction("AppointmentDetails", "PatientAppointments", new { id = appointmentId });
                }

                // Create or update payment record
                var payment = new Payment
                {
                    AppointmentId = appointmentId,
                    PatientId = patient.Id,
                    Amount = appointment.Doctor.Fees,
                    PaymentMethod = "Stripe",
                    PaymentStatus = "Completed",
                    TransactionId = session.PaymentIntentId,
                    PaidAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.Payments.AddAsync(payment);

                // Confirm the appointment
                await _appointmentRepo.ConfirmAppointmentAsync(appointmentId);

                // Send confirmation emails
                await SendConfirmationEmails(appointment, user.Email, payment);

                TempData["Success"] = "Payment successful! Your appointment has been confirmed.";
                return RedirectToAction("AppointmentDetails", "PatientAppointments", new { id = appointmentId });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error processing payment success: {ex.Message}");
                TempData["Error"] = "An error occurred while confirming your payment. Please contact support.";
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");
            }
        }

        /// <summary>
        /// GET: Payment cancelled
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Cancel(int? appointmentId)
        {
            if (!appointmentId.HasValue)
            {
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var appointment = await _appointmentRepo.GetAppointmentDetailsAsync(appointmentId.Value);
            if (appointment == null)
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");

            TempData["Warning"] = "Payment was cancelled. Your appointment is still pending payment to be confirmed.";
            return RedirectToAction("AppointmentDetails", "PatientAppointments", new { id = appointmentId });
        }

        /// <summary>
        /// Sends confirmation emails to both patient and doctor
        /// </summary>
        private async Task SendConfirmationEmails(Appointment appointment, string patientEmail, Payment payment)
        {
            try
            {
                var doctor = appointment.Doctor;
                var patient = appointment.Patient.User;

                // Email to patient
                string patientSubject = "Appointment Confirmed - Payment Received";
                string patientBody = $@"
                    <h2>Appointment Confirmed!</h2>
                    <p>Dear {patient.FullName},</p>
                    <p>Your appointment has been successfully confirmed. Here are the details:</p>
                    <ul>
                        <li><strong>Doctor:</strong> {doctor.User.FullName}</li>
                        <li><strong>Specialization:</strong> {doctor.Specialization?.Name}</li>
                        <li><strong>Date:</strong> {appointment.AppointmentDate:MMMM dd, yyyy}</li>
                        <li><strong>Time:</strong> {appointment.StartTime:hh\\:mm} - {appointment.EndTime:hh\\:mm}</li>
                        <li><strong>Clinic:</strong> {doctor.Clinic?.Name}</li>
                        <li><strong>Consultation Fee:</strong> ${payment.Amount}</li>
                        <li><strong>Transaction ID:</strong> {payment.TransactionId}</li>
                    </ul>
                    <p>Please arrive 10 minutes early for your appointment.</p>
                    <p>If you need to reschedule or cancel, please do so at least 24 hours in advance.</p>
                    <p>Best regards,<br/>Tabibi System</p>
                ";

                await _emailService.SendEmailAsync(patientEmail, patientSubject, patientBody);

                // Email to doctor
                string doctorSubject = "New Appointment - Payment Confirmed";
                string doctorBody = $@"
                    <h2>New Appointment Booking</h2>
                    <p>Dear {doctor.User.FullName},</p>
                    <p>A new appointment has been booked and payment has been received:</p>
                    <ul>
                        <li><strong>Patient:</strong> {patient.FullName}</li>
                        <li><strong>Date:</strong> {appointment.AppointmentDate:MMMM dd, yyyy}</li>
                        <li><strong>Time:</strong> {appointment.StartTime:hh\\:mm} - {appointment.EndTime:hh\\:mm}</li>
                        <li><strong>Consultation Fee:</strong> ${payment.Amount}</li>
                        <li><strong>Status:</strong> Confirmed</li>
                    </ul>
                    <p>Please log in to the portal for more details.</p>
                    <p>Best regards,<br/>Tabibi System</p>
                ";

                await _emailService.SendEmailAsync(doctor.User.Email, doctorSubject, doctorBody);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error sending confirmation emails: {ex.Message}");
                // Don't throw - payment was already successful
            }
        }
    }
}

