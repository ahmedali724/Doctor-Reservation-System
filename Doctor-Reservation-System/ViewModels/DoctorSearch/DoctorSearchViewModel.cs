using System;
using System.Collections.Generic;
using Doctor_Reservation_System.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Routing;

namespace Doctor_Reservation_System.ViewModels.DoctorSearch
{
    public class DoctorSearchViewModel
    {
        public int? SpecializationId { get; set; }

        public int? CityId { get; set; }

        public int? AreaId { get; set; }

        public string? SearchTerm { get; set; }

        public decimal? MaxPrice { get; set; }

        public string? SortBy { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 6;

        public int TotalCount { get; set; }

        public int TotalPages =>
            PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

        public IEnumerable<SelectListItem>? Specializations { get; set; }

        public IEnumerable<SelectListItem>? Cities { get; set; }

        public IEnumerable<SelectListItem>? Areas { get; set; }

        public IEnumerable<SelectListItem>? SortOptions { get; set; }

        public IEnumerable<Doctor> Doctors { get; set; } = new List<Doctor>();

        public HashSet<int> DoctorsWithScheduleIds { get; set; } = new();

        public HashSet<int> FavoriteDoctorIds { get; set; } = new();

        public bool ShowFavoriteAction { get; set; }

        public RouteValueDictionary ToRouteValues(int? page = null)
        {
            var d = new RouteValueDictionary();
            if (SpecializationId.HasValue)
                d["SpecializationId"] = SpecializationId.Value;
            if (CityId.HasValue)
                d["CityId"] = CityId.Value;
            if (AreaId.HasValue)
                d["AreaId"] = AreaId.Value;
            if (MaxPrice.HasValue)
                d["MaxPrice"] = MaxPrice.Value;
            if (!string.IsNullOrWhiteSpace(SearchTerm))
                d["SearchTerm"] = SearchTerm;
            if (!string.IsNullOrWhiteSpace(SortBy))
                d["SortBy"] = SortBy;
            d["Page"] = page ?? Page;
            d["PageSize"] = PageSize;
            return d;
        }
    }
}
