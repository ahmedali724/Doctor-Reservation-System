using Microsoft.AspNetCore.Mvc;
using Doctor_Reservation_System.Repositories;
using Doctor_Reservation_System.ViewModels.DoctorSearch;
using Doctor_Reservation_System.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        public SearchController(
            IDoctorRepository doctorRepository,
            IGenericRepository<Specialization> specializationRepository,
            IGenericRepository<City> cityRepository,
            IGenericRepository<Area> areaRepository)
        {
            _doctorRepository = doctorRepository;
            _specializationRepository = specializationRepository;
            _cityRepository = cityRepository;
            _areaRepository = areaRepository;
        }

        public async Task<IActionResult> Index(DoctorSearchViewModel searchModel)
        {
            var doctors = await _doctorRepository.SearchDoctorsAsync(
                searchModel.SpecializationId,
                searchModel.CityId,
                searchModel.AreaId,
                searchModel.MaxPrice,
                searchModel.SearchTerm
            );

            // Populate Dropdowns
            var specializations = await _specializationRepository.GetAllAsync();
            searchModel.Specializations = specializations
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });

            var cities = await _cityRepository.GetAllAsync();
            searchModel.Cities = cities
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });

            var areas = await _areaRepository.GetAllAsync();
            searchModel.Areas = areas
                .Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.Name });

            searchModel.Doctors = doctors;

            return View(searchModel);
        }
    }
}
