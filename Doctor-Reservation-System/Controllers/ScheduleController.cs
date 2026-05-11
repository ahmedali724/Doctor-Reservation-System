using Microsoft.AspNetCore.Mvc;
using Doctor_Reservation_System.Repositories;
using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.ViewModels.DoctorSchedule;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace Doctor_Reservation_System.Controllers
{
    //[Authorize(Roles = "Doctor")]
    public class ScheduleController : Controller
    {
        private readonly IScheduleRepository _scheduleRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public ScheduleController(
            IScheduleRepository scheduleRepository,
            IDoctorRepository doctorRepository,
            UserManager<ApplicationUser> userManager)
        {
            _scheduleRepository = scheduleRepository;
            _doctorRepository = doctorRepository;
            _userManager = userManager;
        }

        private async Task<Doctor?> GetCurrentDoctorAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return null;
            return await _doctorRepository.GetDoctorByUserIdAsync(userId);
        }

        public async Task<IActionResult> Index()
        {
            var doctor = await GetCurrentDoctorAsync();
            if (doctor == null) return Unauthorized();

            var schedules = await _scheduleRepository.GetSchedulesByDoctorIdAsync(doctor.Id);
            return View(schedules);
        }

        public IActionResult Create()
        {
            return View(new DoctorScheduleViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DoctorScheduleViewModel model)
        {
            var doctor = await GetCurrentDoctorAsync();
            if (doctor == null) return Unauthorized();

            if (ModelState.IsValid)
            {
                var schedule = new DoctorSchedule
                {
                    DoctorId = doctor.Id,
                    DayOfWeek = model.DayOfWeek,
                    StartTime = model.StartTime,
                    EndTime = model.EndTime,
                    AppointmentDuration = model.AppointmentDuration
                };

                await _scheduleRepository.AddAsync(schedule);
                await _scheduleRepository.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await GetCurrentDoctorAsync();
            if (doctor == null) return Unauthorized();

            var schedule = await _scheduleRepository.GetScheduleByIdAndDoctorIdAsync(id, doctor.Id);
            if (schedule == null) return NotFound();

            var model = new DoctorScheduleViewModel
            {
                Id = schedule.Id,
                DoctorId = schedule.DoctorId,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
                AppointmentDuration = schedule.AppointmentDuration
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DoctorScheduleViewModel model)
        {
            var doctor = await GetCurrentDoctorAsync();
            if (doctor == null) return Unauthorized();

            if (id != model.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                var schedule = await _scheduleRepository.GetScheduleByIdAndDoctorIdAsync(id, doctor.Id);
                if (schedule == null) return NotFound();

                schedule.DayOfWeek = model.DayOfWeek;
                schedule.StartTime = model.StartTime;
                schedule.EndTime = model.EndTime;
                schedule.AppointmentDuration = model.AppointmentDuration;

                _scheduleRepository.Update(schedule);
                await _scheduleRepository.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await GetCurrentDoctorAsync();
            if (doctor == null) return Unauthorized();

            var schedule = await _scheduleRepository.GetScheduleByIdAndDoctorIdAsync(id, doctor.Id);
            if (schedule == null) return NotFound();

            return View(schedule);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await GetCurrentDoctorAsync();
            if (doctor == null) return Unauthorized();

            var schedule = await _scheduleRepository.GetScheduleByIdAndDoctorIdAsync(id, doctor.Id);
            if (schedule != null)
            {
                _scheduleRepository.Delete(schedule);
                await _scheduleRepository.SaveAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
