using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Repositories;
using Doctor_Reservation_System.ViewModels.DoctorSearch;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Doctor_Reservation_System.Controllers
{
    public class SearchController : Controller
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Specialization> _specializationRepository;
        private readonly IGenericRepository<City> _cityRepository;
        private readonly IGenericRepository<Area> _areaRepository;
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public SearchController(
            IDoctorRepository doctorRepository,
            IGenericRepository<Specialization> specializationRepository,
            IGenericRepository<City> cityRepository,
            IGenericRepository<Area> areaRepository,
            AppDbContext db,
            UserManager<ApplicationUser> userManager)
        {
            _doctorRepository = doctorRepository;
            _specializationRepository = specializationRepository;
            _cityRepository = cityRepository;
            _areaRepository = areaRepository;
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(DoctorSearchViewModel searchModel)
        {
            if (searchModel.Page < 1)
                searchModel.Page = 1;
            if (searchModel.PageSize < 1 || searchModel.PageSize > 48)
                searchModel.PageSize = 6;

            if (string.IsNullOrWhiteSpace(searchModel.SortBy))
                searchModel.SortBy = "recommended";

            var doctors = await _doctorRepository.SearchDoctorsAsync(
                searchModel.SpecializationId,
                searchModel.CityId,
                searchModel.AreaId,
                searchModel.MaxPrice,
                searchModel.SearchTerm);

            doctors = ApplySort(doctors, searchModel.SortBy).ToList();

            searchModel.TotalCount = doctors.Count;

            var totalPages = searchModel.TotalPages;
            if (totalPages > 0 && searchModel.Page > totalPages)
                searchModel.Page = totalPages;

            var scheduleIds = await _db.DoctorSchedules
                .AsNoTracking()
                .Select(s => s.DoctorId)
                .Distinct()
                .ToListAsync();
            searchModel.DoctorsWithScheduleIds = scheduleIds.ToHashSet();

            searchModel.ShowFavoriteAction = false;
            searchModel.FavoriteDoctorIds = new HashSet<int>();
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Patient"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var patient = await _db.Patients.AsNoTracking()
                        .FirstOrDefaultAsync(p => p.UserId == user.Id);
                    if (patient != null)
                    {
                        searchModel.ShowFavoriteAction = true;
                        var favIds = await _db.Favorites.AsNoTracking()
                            .Where(f => f.PatientId == patient.Id)
                            .Select(f => f.DoctorId)
                            .ToListAsync();
                        searchModel.FavoriteDoctorIds = favIds.ToHashSet();
                    }
                }
            }

            searchModel.Doctors = doctors
                .Skip((searchModel.Page - 1) * searchModel.PageSize)
                .Take(searchModel.PageSize)
                .ToList();

            var specializations = await _specializationRepository.GetAllAsync();
            searchModel.Specializations = specializations
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });

            var cities = await _cityRepository.GetAllAsync();
            searchModel.Cities = cities
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });

            var areas = await _areaRepository.GetAllAsync();
            searchModel.Areas = areas
                .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Name });

            var sortChoices = new (string Value, string Text)[]
            {
                ("recommended", "Recommended"),
                ("rating_desc", "Highest rated"),
                ("fees_asc", "Lowest fee"),
                ("fees_desc", "Highest fee"),
                ("exp_desc", "Most experience"),
                ("name_asc", "Name A–Z")
            };
            searchModel.SortOptions = sortChoices.Select(s => new SelectListItem
            {
                Value = s.Value,
                Text = s.Text,
                Selected = string.Equals(searchModel.SortBy, s.Value, System.StringComparison.OrdinalIgnoreCase)
            });

            return View(searchModel);
        }

        private static IOrderedEnumerable<Doctor> ApplySort(System.Collections.Generic.List<Doctor> doctors, string? sortBy)
        {
            return sortBy switch
            {
                "rating_desc" => doctors.OrderByDescending(d => d.Rating).ThenBy(d => d.User?.FullName),
                "fees_asc" => doctors.OrderBy(d => d.Fees).ThenByDescending(d => d.Rating),
                "fees_desc" => doctors.OrderByDescending(d => d.Fees).ThenByDescending(d => d.Rating),
                "exp_desc" => doctors.OrderByDescending(d => d.ExperienceYears).ThenByDescending(d => d.Rating),
                "name_asc" => doctors.OrderBy(d => d.User?.FullName),
                _ => doctors.OrderByDescending(d => d.Rating).ThenByDescending(d => d.CreatedAt)
            };
        }

        [HttpGet]
        public async Task<IActionResult> ClinicLocation(int id)
        {
            var clinic = await _db.Clinics
                .Include(c => c.City)
                .Include(c => c.Area)
                .Include(c => c.Doctors)
                    .ThenInclude(d => d.User)
                .Include(c => c.Doctors)
                    .ThenInclude(d => d.Specialization)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (clinic == null)
                return NotFound();

            return View("~/Views/Shared/ClinicLocation.cshtml", clinic);
        }
    }
}
