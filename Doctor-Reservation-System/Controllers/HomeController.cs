using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Doctor_Reservation_System.ViewModels.DoctorSearch;
using Doctor_Reservation_System.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;

namespace Doctor_Reservation_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IGenericRepository<Specialization> _specializationRepository;
        private readonly IGenericRepository<City> _cityRepository;
        private readonly IGenericRepository<Area> _areaRepository;

        public HomeController(
            AppDbContext db,
            IGenericRepository<Specialization> specializationRepository,
            IGenericRepository<City> cityRepository,
            IGenericRepository<Area> areaRepository)
        {
            _db = db;
            _specializationRepository = specializationRepository;
            _cityRepository = cityRepository;
            _areaRepository = areaRepository;
        }

        public async Task<IActionResult> Index()
        {
            var specializations = await _specializationRepository.GetAllAsync();
            var cities = await _cityRepository.GetAllAsync();
            var areas = await _areaRepository.GetAllAsync();

            var vm = new HomeIndexViewModel
            {
                Search = new DoctorSearchViewModel
                {
                    Specializations = specializations.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }),
                    Cities = cities.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }),
                    Areas = areas.Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Name })
                },
                FeaturedSpecializations = await _db.Specializations
                    .AsNoTracking()
                    .Include(s => s.Doctors)
                    .OrderByDescending(s => s.Doctors.Count(d => d.IsApproved))
                    .ThenBy(s => s.Name)
                    .Take(8)
                    .ToListAsync(),
                TopDoctors = await _db.Doctors
                    .AsNoTracking()
                    .Where(d => d.IsApproved)
                    .Include(d => d.User)
                    .Include(d => d.Specialization)
                    .Include(d => d.Clinic)
                        .ThenInclude(c => c!.City)
                    .OrderByDescending(d => d.Rating)
                    .ThenByDescending(d => d.CreatedAt)
                    .Take(6)
                    .ToListAsync(),
                ApprovedDoctorsCount = await _db.Doctors.AsNoTracking().CountAsync(d => d.IsApproved),
                SpecializationsCount = await _db.Specializations.AsNoTracking().CountAsync(),
                PatientsCount = await _db.Patients.AsNoTracking().CountAsync(),
                AppointmentsCount = await _db.Appointments.AsNoTracking().CountAsync()
            };

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
