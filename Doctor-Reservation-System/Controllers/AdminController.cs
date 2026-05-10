using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doctor_Reservation_System.Controllers
{
    //[Area("Admin")]
    //[Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // ================= DASHBOARD =================
        public async Task<IActionResult> Dashboard()
        {
            var model = await _adminService.GetDashboardData();
            return View(model);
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

        public async Task<IActionResult> ApproveDoctor(int id)
        {
            await _adminService.ApproveDoctor(id);
            return RedirectToAction("PendingDoctors");
        }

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

        public async Task<IActionResult> DeleteDoctor(int id)
        {
            await _adminService.DeleteDoctor(id);
            return RedirectToAction("AllDoctors");
        }

        public async Task<IActionResult> BlockDoctor(int id)
        {
            await _adminService.BlockDoctor(id);
            return RedirectToAction("AllDoctors");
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

        public async Task<IActionResult> HideReview(int id)
        {
            await _adminService.HideReview(id);
            return RedirectToAction("Reviews");
        }
    }
}
