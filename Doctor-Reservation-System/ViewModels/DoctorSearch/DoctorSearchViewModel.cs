using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Doctor_Reservation_System.Models;

namespace Doctor_Reservation_System.ViewModels.DoctorSearch
{
    public class DoctorSearchViewModel
    {
        public int? SpecializationId { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string? SearchTerm { get; set; }
        public decimal? MaxPrice { get; set; }

        public IEnumerable<SelectListItem>? Specializations { get; set; }
        public IEnumerable<SelectListItem>? Cities { get; set; }
        public IEnumerable<SelectListItem>? Areas { get; set; }

        public IEnumerable<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
