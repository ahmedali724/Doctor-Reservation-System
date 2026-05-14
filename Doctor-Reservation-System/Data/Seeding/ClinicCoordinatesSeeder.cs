using Doctor_Reservation_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Reservation_System.Data.Seeding
{
    /// <summary>
    /// Helper class to seed clinic coordinates for existing clinics
    /// This is useful for adding location data to clinics that don't have coordinates yet
    /// </summary>
    public static class ClinicCoordinatesSeeder
    {
        /// <summary>
        /// Seeds sample coordinates for clinics in major Egyptian cities
        /// Call this method from Program.cs or a migration
        /// </summary>
        public static async Task SeedClinicCoordinatesAsync(AppDbContext context)
        {
            // Sample coordinates for major Egyptian cities
            // These are approximate city center coordinates - replace with actual clinic addresses
            var cityCoordinates = new Dictionary<string, (double Lat, double Lng)>
            {
                { "Cairo", (30.0444, 31.2357) },
                { "Alexandria", (31.2001, 29.9187) },
                { "Giza", (30.0131, 31.2089) },
                { "Shubra El Kheima", (30.1286, 31.2422) },
                { "Port Said", (31.2653, 32.3019) },
                { "Suez", (29.9668, 32.5498) },
                { "Luxor", (25.6872, 32.6396) },
                { "Mansoura", (31.0409, 31.3785) },
                { "Tanta", (30.7865, 31.0004) },
                { "Asyut", (27.1809, 31.1837) },
                { "Ismailia", (30.5903, 32.2654) },
                { "Faiyum", (29.3084, 30.8428) },
                { "Zagazig", (30.5877, 31.5021) },
                { "Aswan", (24.0889, 32.8998) },
                { "Damietta", (31.4175, 31.8144) },
                { "Damanhur", (31.0341, 30.4682) },
                { "Minya", (28.0871, 30.7618) },
                { "Beni Suef", (29.0661, 31.0994) },
                { "Qena", (26.1551, 32.7160) },
                { "Sohag", (26.5569, 31.6948) }
            };

            // Get all clinics without coordinates
            var clinicsWithoutCoordinates = await context.Clinics
                .Include(c => c.City)
                .Include(c => c.Area)
                .Where(c => c.Latitude == null || c.Longitude == null)
                .ToListAsync();

            if (!clinicsWithoutCoordinates.Any())
            {
                Console.WriteLine("All clinics already have coordinates.");
                return;
            }

            Console.WriteLine($"Found {clinicsWithoutCoordinates.Count} clinics without coordinates.");

            foreach (var clinic in clinicsWithoutCoordinates)
            {
                var cityName = clinic.City?.Name;
                
                if (cityName != null && cityCoordinates.ContainsKey(cityName))
                {
                    var (baseLat, baseLng) = cityCoordinates[cityName];
                    
                    // Add small random offset to spread clinics around the city
                    // This creates a more realistic distribution
                    var random = new Random(clinic.Id); // Use clinic ID as seed for consistency
                    var latOffset = (random.NextDouble() - 0.5) * 0.05; // ~5km radius
                    var lngOffset = (random.NextDouble() - 0.5) * 0.05;
                    
                    clinic.Latitude = baseLat + latOffset;
                    clinic.Longitude = baseLng + lngOffset;
                    
                    Console.WriteLine($"Updated clinic '{clinic.Name}' in {cityName} with coordinates: {clinic.Latitude:F6}, {clinic.Longitude:F6}");
                }
                else
                {
                    Console.WriteLine($"Warning: No coordinates found for city '{cityName}' for clinic '{clinic.Name}'");
                }
            }

            await context.SaveChangesAsync();
            Console.WriteLine($"Successfully updated {clinicsWithoutCoordinates.Count(c => c.Latitude != null)} clinics with coordinates.");
        }

        /// <summary>
        /// Updates a specific clinic with exact coordinates
        /// Useful for setting precise locations for individual clinics
        /// </summary>
        public static async Task UpdateClinicCoordinatesAsync(
            AppDbContext context, 
            int clinicId, 
            double latitude, 
            double longitude)
        {
            var clinic = await context.Clinics.FindAsync(clinicId);
            
            if (clinic == null)
            {
                throw new ArgumentException($"Clinic with ID {clinicId} not found.");
            }

            // Validate coordinates
            if (latitude < -90 || latitude > 90)
            {
                throw new ArgumentException("Latitude must be between -90 and 90 degrees.");
            }

            if (longitude < -180 || longitude > 180)
            {
                throw new ArgumentException("Longitude must be between -180 and 180 degrees.");
            }

            clinic.Latitude = latitude;
            clinic.Longitude = longitude;

            await context.SaveChangesAsync();
            
            Console.WriteLine($"Updated clinic '{clinic.Name}' with coordinates: {latitude:F6}, {longitude:F6}");
        }

        /// <summary>
        /// Batch update multiple clinics with their specific coordinates
        /// </summary>
        public static async Task BatchUpdateClinicCoordinatesAsync(
            AppDbContext context,
            Dictionary<int, (double Latitude, double Longitude)> clinicCoordinates)
        {
            foreach (var (clinicId, coordinates) in clinicCoordinates)
            {
                try
                {
                    await UpdateClinicCoordinatesAsync(context, clinicId, coordinates.Latitude, coordinates.Longitude);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error updating clinic {clinicId}: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Example usage: How to call this seeder
        /// Add this to your Program.cs after app.Run() or in a separate seeding endpoint
        /// </summary>
        public static void ExampleUsage()
        {
            /*
            // In Program.cs, after building the app:
            
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                
                // Option 1: Seed all clinics with approximate coordinates
                await ClinicCoordinatesSeeder.SeedClinicCoordinatesAsync(context);
                
                // Option 2: Update specific clinic with exact coordinates
                await ClinicCoordinatesSeeder.UpdateClinicCoordinatesAsync(
                    context, 
                    clinicId: 1, 
                    latitude: 30.0444, 
                    longitude: 31.2357
                );
                
                // Option 3: Batch update multiple clinics
                var coordinates = new Dictionary<int, (double, double)>
                {
                    { 1, (30.0444, 31.2357) },  // Clinic 1 in Cairo
                    { 2, (31.2001, 29.9187) },  // Clinic 2 in Alexandria
                    { 3, (30.0131, 31.2089) }   // Clinic 3 in Giza
                };
                await ClinicCoordinatesSeeder.BatchUpdateClinicCoordinatesAsync(context, coordinates);
            }
            */
        }
    }

    /// <summary>
    /// Extension methods for easy coordinate validation
    /// </summary>
    public static class CoordinateExtensions
    {
        public static bool HasValidCoordinates(this Clinic clinic)
        {
            return clinic.Latitude.HasValue 
                && clinic.Longitude.HasValue
                && clinic.Latitude.Value >= -90 
                && clinic.Latitude.Value <= 90
                && clinic.Longitude.Value >= -180 
                && clinic.Longitude.Value <= 180;
        }

        public static string GetGoogleMapsUrl(this Clinic clinic)
        {
            if (!clinic.HasValidCoordinates())
                return string.Empty;

            return $"https://www.google.com/maps/dir/?api=1&destination={clinic.Latitude},{clinic.Longitude}";
        }

        public static string GetOpenStreetMapUrl(this Clinic clinic)
        {
            if (!clinic.HasValidCoordinates())
                return string.Empty;

            return $"https://www.openstreetmap.org/?mlat={clinic.Latitude}&mlon={clinic.Longitude}&zoom=15";
        }

        public static string GetCoordinatesString(this Clinic clinic)
        {
            if (!clinic.HasValidCoordinates())
                return "Coordinates not available";

            return $"{clinic.Latitude:F6}, {clinic.Longitude:F6}";
        }
    }
}
