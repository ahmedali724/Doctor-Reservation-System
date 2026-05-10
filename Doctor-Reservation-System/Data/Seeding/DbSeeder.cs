using Doctor_Reservation_System.Models;
using Microsoft.AspNetCore.Identity;

namespace Doctor_Reservation_System.Data.Seeding
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext context)
        {
            // Doctor User
            if (await userManager.FindByEmailAsync("doctor@test.com") == null)
            {
                var doctorUser = new ApplicationUser
                {
                    UserName = "doctor@test.com",
                    Email = "doctor@test.com",
                    FullName = "Ahmed Hassan",
                    Gender = Gender.Male,
                    Address = "Nasr City"
                };

                await userManager.CreateAsync(doctorUser, "Doctor@123");

                await userManager.AddToRoleAsync(doctorUser, "Doctor");

                var doctor = new Doctor
                {
                    UserId = doctorUser.Id,
                    SpecializationId = 1,
                    ClinicId = 1,
                    ExperienceYears = 10,
                    Fees = 400,
                    About = "Experienced Cardiologist",
                    IsApproved = true
                };

                context.Doctors.Add(doctor);
            }

            // Patient User
            if (await userManager.FindByEmailAsync("patient@test.com") == null)
            {
                var patientUser = new ApplicationUser
                {
                    UserName = "patient@test.com",
                    Email = "patient@test.com",
                    FullName = "Mohamed Ali",
                    Gender = Gender.Male,
                    Address = "Maadi"
                };

                await userManager.CreateAsync(patientUser, "Patient@123");

                await userManager.AddToRoleAsync(patientUser, "Patient");

                var patient = new Patient
                {
                    UserId = patientUser.Id,
                    BloodType = BloodType.O_Positive
                };

                context.Patients.Add(patient);
            }

            await context.SaveChangesAsync();
        }
    }
}
