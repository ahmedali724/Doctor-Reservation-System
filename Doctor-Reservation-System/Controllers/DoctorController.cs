using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Doctor_Reservation_System.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Doctor_Reservation_System.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private readonly IDoctorRepository _doctorRepo;
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly IGenericRepository<Specialization> _specializationRepo;
        private readonly IGenericRepository<Clinic> _clinicRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public DoctorController(
            IDoctorRepository doctorRepo,
            IAppointmentRepository appointmentRepo,
            IGenericRepository<Specialization> specializationRepo,
            IGenericRepository<Clinic> clinicRepo,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env)
        {
            _doctorRepo = doctorRepo;
            _appointmentRepo = appointmentRepo;
            _specializationRepo = specializationRepo;
            _clinicRepo = clinicRepo;
            _userManager = userManager;
            _env = env;
        }

        public IActionResult Index() => RedirectToAction(nameof(Dashboard));

        // ─── PENDING APPROVAL PAGE ────────────────────────────────────────────────
        [AllowAnonymous]
        public async Task<IActionResult> PendingApproval()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var doctor = await _doctorRepo.GetDoctorByUserIdAsync(user.Id);
            if (doctor == null) return NotFound("Doctor profile not found");

            // If already approved, redirect to dashboard
            if (doctor.IsApproved)
                return RedirectToAction(nameof(Dashboard));

            return View(doctor);
        }

        // ─── HELPER: Check if doctor is approved ──────────────────────────────────
        private async Task<Doctor?> GetApprovedDoctorAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;

            var doctor = await _doctorRepo.GetDoctorByUserIdAsync(user.Id);
            if (doctor == null || !doctor.IsApproved)
                return null;

            return doctor;
        }

        // Dashboard: View Appointments
        public async Task<IActionResult> Dashboard()
        {
            var doctor = await GetApprovedDoctorAsync();
            if (doctor == null) return RedirectToAction(nameof(PendingApproval));

            var appointments = await _appointmentRepo.GetAppointmentsByDoctorIdAsync(doctor.Id);
            return View(appointments);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAppointmentStatus(int appointmentId, AppointmentStatus status)
        {
            var doctor = await GetApprovedDoctorAsync();
            if (doctor == null) return RedirectToAction(nameof(PendingApproval));

            var appointment = await _appointmentRepo.GetByIdAsync(appointmentId);
            if (appointment == null || appointment.DoctorId != doctor.Id)
            {
                return NotFound("Appointment not found or access denied.");
            }

            appointment.Status = status;
            _appointmentRepo.Update(appointment);
            await _appointmentRepo.SaveAsync();

            ViewBag.SuccessMessage = "Appointment status updated successfully.";
            return RedirectToAction(nameof(Dashboard));
        }

        // Profile Details
        public async Task<IActionResult> Profile()
        {
            var doctor = await GetApprovedDoctorAsync();
            if (doctor == null) return RedirectToAction(nameof(PendingApproval));

            var viewModel = new DoctorProfileViewModel
            {
                Id = doctor.Id,
                FullName = doctor.User.FullName ?? doctor.User.UserName!,
                Email = doctor.User.Email!,
                Phone = doctor.User.PhoneNumber,
                SpecializationName = doctor.Specialization?.Name,
                ClinicName = doctor.Clinic?.Name,
                ClinicAddress = doctor.Clinic?.Address,
                ExperienceYears = doctor.ExperienceYears,
                Fees = doctor.Fees,
                About = doctor.About,
                Rating = doctor.Rating,
                IsApproved = doctor.IsApproved,
                LicenseFile = doctor.LicenseFile,
                ImageUrl = doctor.ImageUrl
            };

            return View(viewModel);
        }

        // Edit Profile (GET)
        public async Task<IActionResult> EditProfile()
        {
            var doctor = await GetApprovedDoctorAsync();
            if (doctor == null) return RedirectToAction(nameof(PendingApproval));

            var specializations = await _specializationRepo.GetAllAsync();
            var clinics = await _clinicRepo.GetAllAsync();

            var viewModel = new DoctorEditProfileViewModel
            {
                Id = doctor.Id,
                SpecializationId = doctor.SpecializationId,
                ClinicId = doctor.ClinicId,
                ExperienceYears = doctor.ExperienceYears,
                Fees = doctor.Fees,
                About = doctor.About,
                ExistingLicenseFile = doctor.LicenseFile,
                ExistingImageUrl = doctor.ImageUrl,
                Specializations = specializations.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }),
                Clinics = clinics.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            };

            return View(viewModel);
        }

        // Edit Profile (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(DoctorEditProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var specializations = await _specializationRepo.GetAllAsync();
                var clinics = await _clinicRepo.GetAllAsync();
                model.Specializations = specializations.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });
                model.Clinics = clinics.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
                return View(model);
            }

            var doctor = await GetApprovedDoctorAsync();
            if (doctor == null || doctor.Id != model.Id) return RedirectToAction(nameof(PendingApproval));

            doctor.ExperienceYears = model.ExperienceYears;
            doctor.Fees = model.Fees;
            doctor.About = model.About;
            doctor.SpecializationId = model.SpecializationId;
            doctor.ClinicId = model.ClinicId;

            // Handle License Upload
            if (model.LicenseUpload != null && model.LicenseUpload.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "licenses");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.LicenseUpload.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.LicenseUpload.CopyToAsync(stream);
                }

                // Delete old license file if exists
                if (!string.IsNullOrEmpty(doctor.LicenseFile))
                {
                    var oldFilePath = Path.Combine(_env.WebRootPath, doctor.LicenseFile.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                doctor.LicenseFile = "/uploads/licenses/" + uniqueFileName;
            }

            // Handle Image Upload
            if (model.ImageUpload != null && model.ImageUpload.Length > 0)
            {
                // Validate image file
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var extension = Path.GetExtension(model.ImageUpload.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("ImageUpload", "Only image files (jpg, jpeg, png, gif) are allowed.");
                    var specializations = await _specializationRepo.GetAllAsync();
                    var clinics = await _clinicRepo.GetAllAsync();
                    model.Specializations = specializations.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });
                    model.Clinics = clinics.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
                    return View(model);
                }

                // Validate file size (max 5MB)
                if (model.ImageUpload.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageUpload", "Image file size cannot exceed 5MB.");
                    var specializations = await _specializationRepo.GetAllAsync();
                    var clinics = await _clinicRepo.GetAllAsync();
                    model.Specializations = specializations.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });
                    model.Clinics = clinics.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
                    return View(model);
                }

                var imageFolder = Path.Combine(_env.WebRootPath, "uploads", "DoctorImages");
                Directory.CreateDirectory(imageFolder);

                var uniqueImageName = Guid.NewGuid().ToString() + extension;
                var imagePath = Path.Combine(imageFolder, uniqueImageName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await model.ImageUpload.CopyToAsync(stream);
                }

                // Delete old image if exists
                if (!string.IsNullOrEmpty(doctor.ImageUrl))
                {
                    var oldImagePath = Path.Combine(_env.WebRootPath, doctor.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                doctor.ImageUrl = "/uploads/DoctorImages/" + uniqueImageName;
            }

            _doctorRepo.Update(doctor);
            await _doctorRepo.SaveAsync();

            ViewBag.SuccessMessage = "Profile updated successfully.";
            return RedirectToAction(nameof(Profile));
        }
    }
}
