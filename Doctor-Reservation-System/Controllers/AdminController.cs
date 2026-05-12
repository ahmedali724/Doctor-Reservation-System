using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doctor_Reservation_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly IUserDeletionService _userDeletionService;

        public AdminController(IAdminService adminService, IUserDeletionService userDeletionService)
        {
            _adminService = adminService;
            _userDeletionService = userDeletionService;
        }

        // ================= DASHBOARD =================
        public IActionResult Index() => RedirectToAction(nameof(Dashboard));

        public async Task<IActionResult> Dashboard()
        {
            var model = await _adminService.GetDashboardData();
            return View(model);
        }

        // ================= REPORTS =================
        public async Task<IActionResult> Reports()
        {
            var data = await _adminService.GetReportsData();
            return View(data);
        }

        // ================= DOCTORS =================
        public async Task<IActionResult> PendingDoctors()
        {
            var data = await _adminService.GetPendingDoctors();
            return View(data);
        }

        public async Task<IActionResult> AllDoctors()
        {
            var data = await _adminService.GetAllDoctors();
            return View(data);
        }

        public async Task<IActionResult> DoctorDetails(int id)
        {
            var doctor = await _adminService.GetDoctorById(id);
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveDoctor(int id)
        {
            await _adminService.ApproveDoctor(id);
            return RedirectToAction("PendingDoctors");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectDoctor(int id)
        {
            await _adminService.RejectDoctor(id);
            return RedirectToAction("PendingDoctors");
        }

        public async Task<IActionResult> EditDoctor(int id)
        {
            var doctor = await _adminService.GetDoctorById(id);
            return View(doctor);
        }

        [HttpPost]
        public async Task<IActionResult> EditDoctor(Doctor model)
        {
            await _adminService.UpdateDoctor(model);
            return RedirectToAction("AllDoctors");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _adminService.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUserConfirmed(string id)
        {
            try
            {
                var success = await _userDeletionService.DeleteUserAsync(id);
                if (success)
                {
                    return RedirectToAction("Users");
                }
                else
                {
                    var user = await _adminService.GetUserById(id);
                    ModelState.AddModelError(string.Empty, "Failed to delete the user. The user might not exist or an error occurred during deletion.");
                    return View(user);
                }
            }
            catch (Exception ex)
            {
                var user = await _adminService.GetUserById(id);
                ModelState.AddModelError(string.Empty, $"Cannot delete this user because an unexpected error occurred: {ex.Message}");
                return View(user);
            }
        }

        // ================= USERS =================
        public async Task<IActionResult> Users()
        {
            var users = await _adminService.GetUsers();
            return View(users);
        }

        public async Task<IActionResult> UserDetails(string id)
        {
            var user = await _adminService.GetUserById(id);
            return View(user);
        }

        public async Task<IActionResult> ToggleUserStatus(string id)
        {
            await _adminService.ToggleUserStatus(id);
            return RedirectToAction("Users");
        }

        public async Task<IActionResult> AssignRole(string id)
        {
            var user = await _adminService.GetUserById(id);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> AssignRole(string id, string role)
        {
            await _adminService.AssignRole(id, role);
            return RedirectToAction("Users");
        }

        // ================= SPECIALIZATIONS =================
        public async Task<IActionResult> Specializations()
        {
            var data = await _adminService.GetSpecializations();
            return View(data);
        }

        public IActionResult CreateSpecialization()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSpecialization(Specialization model)
        {
            await _adminService.AddSpecialization(model);
            return RedirectToAction("Specializations");
        }

        public async Task<IActionResult> EditSpecialization(int id)
        {
            var spec = await _adminService.GetSpecializationById(id);
            return View(spec);
        }

        [HttpPost]
        public async Task<IActionResult> EditSpecialization(Specialization model)
        {
            await _adminService.UpdateSpecialization(model);
            return RedirectToAction("Specializations");
        }

        public async Task<IActionResult> DeleteSpecialization(int id)
        {
            await _adminService.DeleteSpecialization(id);
            return RedirectToAction("Specializations");
        }

        // ================= REVIEWS =================
        public async Task<IActionResult> Reviews()
        {
            var data = await _adminService.GetReviews();
            return View(data);
        }

        public async Task<IActionResult> DeleteReview(int id)
        {
            await _adminService.DeleteReview(id);
            return RedirectToAction("Reviews");
        }
    }
}
