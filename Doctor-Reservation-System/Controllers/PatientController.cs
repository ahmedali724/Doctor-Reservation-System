using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Doctor_Reservation_System.ViewModels.Patient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Doctor_Reservation_System.Controllers
{
    [Authorize(Roles = "Patient")]
    public class PatientController : Controller
    {
        private readonly IPatientRepository _patientRepo;
        private readonly IGenericRepository<Favorite> _favouriteRepo;
        private readonly IReviewRepository _reviewRepo;
        private readonly IGenericRepository<Appointment> _appointmentRepo;
        private readonly IDoctorRepository _doctorRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public PatientController(
            IPatientRepository patientRepo,
            IGenericRepository<Favorite> favouriteRepo,
            IReviewRepository reviewRepo,
            IGenericRepository<Appointment> appointmentRepo,
            IDoctorRepository doctorRepo,
            UserManager<ApplicationUser> userManager
        )
        {
            _patientRepo = patientRepo;
            _favouriteRepo = favouriteRepo;
            _reviewRepo = reviewRepo;
            _appointmentRepo = appointmentRepo;
            _doctorRepo = doctorRepo;
            _userManager = userManager;
        }
        public IActionResult Index() => RedirectToAction(nameof(Profile));

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound("Patient not found");

            var patientProfile = await _patientRepo.GetPatientWithUserAsync(user.Id);
            if (patientProfile == null) return NotFound("Patient profile not found");

            var allReviews = await _patientRepo.GetPatientReviewsAsync(patientProfile.Id);
            var allAppointments = await _patientRepo.GetPatientAppointmentsAsync(patientProfile.Id);
            var allFavorites = await _patientRepo.GetPatientFavoritesAsync(patientProfile.Id);


            var ProfileViewModel = new PatientProfileViewModel
            {
                Id = patientProfile.Id,
                FullName = patientProfile.User.FullName ?? patientProfile.User.UserName,
                Email = patientProfile.User.Email,
                Phone = patientProfile.User.PhoneNumber,
                BloodType = patientProfile.BloodType,
                Reviews = allReviews,
                Appointments = allAppointments,
                Favorites = allFavorites,
            };

            return View(ProfileViewModel);
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound("Patient not found");

            var patientProfile = await _patientRepo.GetPatientWithUserAsync(user.Id);
            if (patientProfile == null) return NotFound("Patient profile not found");

            var viewModel = new PatientEditViewModel
            {
                Id = patientProfile.Id,
                FullName = user.FullName ?? user.UserName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                BloodType = patientProfile.BloodType,
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(PatientEditViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.PhoneNumber = model.Phone;
            await _userManager.UpdateAsync(user);

            var patientProfile = await _patientRepo.GetPatientWithUserAsync(user.Id);
            patientProfile.BloodType = model.BloodType;
            _patientRepo.Update(patientProfile);
            await _patientRepo.SaveAsync();

            return RedirectToAction(nameof(Profile));
        }

        [HttpGet]
        public async Task<IActionResult> ManageFavorites()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var patientProfile = await _patientRepo.GetPatientWithUserAsync(user.Id);
            if (patientProfile == null) return NotFound();

            var favorites = await _patientRepo.GetPatientFavoritesWithDoctorAsync(patientProfile.Id);

            var viewModel = new ManageFavoritesViewModel
            {
                Favorites = favorites.Select(f => new FavoriteItemViewModel
                {
                    FavoriteId = f.Id,
                    DoctorId = f.DoctorId,
                    DoctorName = f.Doctor.User.FullName ?? f.Doctor.User.UserName,
                    Specialization = f.Doctor.Specialization?.Name ?? "N/A",
                    ClinicName = f.Doctor.Clinic?.Name ?? "N/A",
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFavorite(int favoriteId)
        {
            var favorite = await _favouriteRepo.GetByIdAsync(favoriteId);
            if (favorite == null) return NotFound();

            _favouriteRepo.Delete(favorite);
            await _favouriteRepo.SaveAsync();

            return RedirectToAction(nameof(ManageFavorites));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddFavourite(int doctorId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var patientProfile = await _patientRepo.GetPatientWithUserAsync(user.Id);
            if (patientProfile == null) return NotFound();

            var existing = (await _favouriteRepo.GetAllAsync())
                .FirstOrDefault(f => f.PatientId == patientProfile.Id && f.DoctorId == doctorId);

            if (existing != null)
                return RedirectToAction("Index", "Home"); 

            var favorite = new Favorite
            {
                PatientId = patientProfile.Id,
                DoctorId = doctorId
            };

            await _favouriteRepo.AddAsync(favorite);
            await _favouriteRepo.SaveAsync();
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public async Task<IActionResult> ManageReviews()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var patientProfile = await _patientRepo.GetPatientWithUserAsync(user.Id);
            if (patientProfile == null) return NotFound();

            var reviews = await _patientRepo.GetPatientReviewsWithDoctorAsync(patientProfile.Id);

            var viewModel = new ManageReviewsViewModel
            {
                Reviews = reviews.Select(r => new ReviewItemViewModel
                {
                    ReviewId      = r.Id,
                    DoctorId      = r.DoctorId,
                    DoctorName    = r.Doctor.User.FullName ?? r.Doctor.User.UserName,
                    Specialization = r.Doctor.Specialization?.Name ?? "N/A",
                    Rate          = r.Rate,
                    Comment       = r.Comment,
                    CreatedAt     = r.CreatedAt,
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(int reviewId)
        {
            var review = await _reviewRepo.GetByIdAsync(reviewId);
            if (review == null) return NotFound();

            _reviewRepo.Delete(review);
            await _reviewRepo.SaveAsync();

            return RedirectToAction(nameof(ManageReviews));
        }
        [HttpGet]
        public async Task<IActionResult> AddReview(int appointmentId)
        {
            var appointment = await _appointmentRepo.GetByIdAsync(appointmentId);

            if (appointment == null || appointment.Status != AppointmentStatus.Completed)
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");

            // Ensure the appointment date has actually passed before allowing review
            var appointmentEndDateTime = appointment.AppointmentDate.Date.Add(appointment.EndTime);
            if (appointmentEndDateTime > DateTime.Now)
            {
                TempData["Error"] = "You can only review appointments after they have been completed and the appointment time has passed.";
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var patients = await _patientRepo.GetAllAsync();
            var patient = patients.FirstOrDefault(p => p.UserId == userId);

            if (patient == null)
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");

            // Verify this patient owns this appointment
            if (appointment.PatientId != patient.Id)
            {
                TempData["Error"] = "You can only review your own appointments.";
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");
            }

            var alreadyReviewed = await _reviewRepo.HasPatientReviewedDoctorAsync(patient.Id, appointment.DoctorId);
            if (alreadyReviewed)
            {
                TempData["Error"] = "You have already reviewed this doctor.";
                return RedirectToAction("PatientAllAppointments", "PatientAppointments");
            }

            var vm = new AddReviewViewModel
            {
                DoctorId = appointment.DoctorId,  
                PatientId = patient.Id
            };

            return View(vm);  
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(AddReviewViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var review = new Review
            {
                DoctorId = vm.DoctorId,
                PatientId = vm.PatientId,
                Rate = vm.Rate,
                Comment = vm.Comment,
                CreatedAt = DateTime.Now
            };

            await _reviewRepo.AddAsync(review);
            await _reviewRepo.SaveAsync();

            return RedirectToAction("PatientAllAppointments", "PatientAppointments");
        }
    }
}
