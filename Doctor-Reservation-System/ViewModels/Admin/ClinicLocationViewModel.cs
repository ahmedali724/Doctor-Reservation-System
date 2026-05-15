using System.ComponentModel.DataAnnotations;

namespace Doctor_Reservation_System.ViewModels.Admin
{
    /// <summary>
    /// ViewModel for managing clinic location coordinates in admin panel
    /// </summary>
    public class ClinicLocationViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Clinic Name")]
        public string Name { get; set; }

        [Display(Name = "Address")]
        public string Address { get; set; }

        [Display(Name = "City")]
        public string CityName { get; set; }

        [Display(Name = "Area")]
        public string AreaName { get; set; }

        [Display(Name = "Latitude")]
        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90 degrees")]
        public double? Latitude { get; set; }

        [Display(Name = "Longitude")]
        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180 degrees")]
        public double? Longitude { get; set; }

        [Display(Name = "Has Coordinates")]
        public bool HasCoordinates => Latitude.HasValue && Longitude.HasValue;

        [Display(Name = "Coordinates")]
        public string CoordinatesDisplay => HasCoordinates 
            ? $"{Latitude:F6}, {Longitude:F6}" 
            : "Not set";
    }

    /// <summary>
    /// ViewModel for editing clinic coordinates
    /// </summary>
    public class EditClinicLocationViewModel
    {
        public int ClinicId { get; set; }

        [Required]
        [Display(Name = "Clinic Name")]
        public string ClinicName { get; set; }

        [Required]
        [Display(Name = "Latitude")]
        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90 degrees")]
        public double Latitude { get; set; }

        [Required]
        [Display(Name = "Longitude")]
        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180 degrees")]
        public double Longitude { get; set; }

        [Display(Name = "Address")]
        public string Address { get; set; }

        [Display(Name = "City")]
        public string CityName { get; set; }

        [Display(Name = "Area")]
        public string AreaName { get; set; }
    }

    /// <summary>
    /// ViewModel for listing clinics with location status
    /// </summary>
    public class ClinicLocationListViewModel
    {
        public List<ClinicLocationViewModel> Clinics { get; set; } = new();
        
        public int TotalClinics => Clinics.Count;
        
        public int ClinicsWithCoordinates => Clinics.Count(c => c.HasCoordinates);
        
        public int ClinicsWithoutCoordinates => Clinics.Count(c => !c.HasCoordinates);
        
        public double CompletionPercentage => TotalClinics > 0 
            ? (double)ClinicsWithCoordinates / TotalClinics * 100 
            : 0;
    }
}
