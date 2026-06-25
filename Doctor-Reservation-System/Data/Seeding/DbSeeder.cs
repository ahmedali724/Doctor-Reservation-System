using Doctor_Reservation_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Reservation_System.Data.Seeding
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext context)
        {
            Console.WriteLine("--- Starting Database Seeding ---");
            
            await SeedSpecializationsAsync(context);
            await SeedCitiesAndAreasAsync(context);
            await SeedClinicsAsync(context);
            
            await SeedPatientsAsync(userManager, context);
            await SeedDoctorsAsync(userManager, context);
            await SeedDoctorSchedulesAsync(context);
            await SeedAppointmentsAsync(context);
            await SeedReviewsAsync(context);
            await SeedAdminAsync(userManager, roleManager);

            Console.WriteLine("--- Database Seeding Completed ---");
        }
        private static async Task SeedAdminAsync(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager)
        {
            const string adminEmail = "admin@tabibi.com";
            const string adminPassword = "Admin@123";

            // Create Admin Role if not exists
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // Check if admin already exists
            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

            if (existingAdmin == null)
            {
                Console.WriteLine("Seeding Admin User...");

                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    Gender = Gender.Male,
                    Address = "Tabibi Headquarters",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");

                    Console.WriteLine("Admin user created successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to create admin user.");

                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine(error.Description);
                    }
                }
            }
            else
            {
                Console.WriteLine("Admin user already exists.");
            }
        }

        private static async Task SeedSpecializationsAsync(AppDbContext context)
        {
            if (!await context.Specializations.AnyAsync())
            {
                Console.WriteLine("Seeding Specializations...");
                var specializations = new List<Specialization>
                {
                    new Specialization { Name = "Cardiology" },
                    new Specialization { Name = "Dentistry" },
                    new Specialization { Name = "Dermatology" },
                    new Specialization { Name = "Neurology" },
                    new Specialization { Name = "Pediatrics" },
                    new Specialization { Name = "Orthopedics" },
                    new Specialization { Name = "Ophthalmology" },
                    new Specialization { Name = "Psychiatry" }
                };
                context.Specializations.AddRange(specializations);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedCitiesAndAreasAsync(AppDbContext context)
        {
            if (!await context.Cities.AnyAsync())
            {
                Console.WriteLine("Seeding Cities and Areas...");
                var cairo = new City { Name = "Cairo" };
                var alex = new City { Name = "Alexandria" };
                context.Cities.AddRange(cairo, alex);
                await context.SaveChangesAsync();

                var areas = new List<Area>
                {
                    new Area { Name = "Nasr City", CityId = cairo.Id },
                    new Area { Name = "Maadi", CityId = cairo.Id },
                    new Area { Name = "Heliopolis", CityId = cairo.Id },
                    new Area { Name = "Downtown", CityId = cairo.Id },
                    new Area { Name = "Zamalek", CityId = cairo.Id },
                    new Area { Name = "Dokki", CityId = cairo.Id },
                    new Area { Name = "Sidi Gaber", CityId = alex.Id }
                };
                context.Areas.AddRange(areas);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedClinicsAsync(AppDbContext context)
        {
            if (!await context.Clinics.AnyAsync())
            {
                Console.WriteLine("Seeding Clinics...");
                var clinics = new List<Clinic>
                {
                    new Clinic { Name = "Heart Care Center", Address = "123 Nasr City St", CityId = 1, AreaId = 1 },
                    new Clinic { Name = "Smile Dental Clinic", Address = "45 Maadi Rd", CityId = 1, AreaId = 2 },
                    new Clinic { Name = "Skin & Laser Center", Address = "78 Heliopolis Ave", CityId = 1, AreaId = 3 },
                    new Clinic { Name = "Brain & Nerve Clinic", Address = "90 Downtown Blvd", CityId = 1, AreaId = 4 },
                    new Clinic { Name = "Kids Health Center", Address = "11 Zamalek St", CityId = 1, AreaId = 5 },
                    new Clinic { Name = "Bone & Joint Clinic", Address = "22 Dokki Rd", CityId = 1, AreaId = 6 },
                    new Clinic { Name = "Mind Wellness Clinic", Address = "33 Sidi Gaber St", CityId = 2, AreaId = 7 }
                };
                context.Clinics.AddRange(clinics);
                await context.SaveChangesAsync();
            }
        }
        private static async Task SeedPatientsAsync(UserManager<ApplicationUser> userManager, AppDbContext context)
        {
            var patientsData = new List<(string Email, string Name, BloodType Blood)>
            {
                ("patient1@test.com", "Mohamed Ali", BloodType.O_Positive),
                ("patient2@test.com", "Sara Ahmed", BloodType.A_Positive),
                ("patient3@test.com", "Khaled Youssef", BloodType.B_Negative),
                ("patient4@test.com", "Mona Hassan", BloodType.AB_Positive),
                ("patient5@test.com", "Omar Ibrahim", BloodType.O_Negative)
            };

            foreach (var p in patientsData)
            {
                if (await userManager.FindByEmailAsync(p.Email) == null)
                {
                    Console.WriteLine($"Seeding Patient: {p.Email}");
                    var user = new ApplicationUser
                    {
                        UserName = p.Email,
                        Email = p.Email,
                        FullName = p.Name,
                        Gender = p.Email.Contains("Sara") || p.Email.Contains("Mona") ? Gender.Female : Gender.Male,
                        Address = "Cairo, Egypt",
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(user, "Patient@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "Patient");

                        var patient = new Patient
                        {
                            UserId = user.Id,
                            BloodType = p.Blood
                        };
                        context.Patients.Add(patient);
                    }
                }
            }
            await context.SaveChangesAsync();
        }

        private static async Task SeedDoctorsAsync(UserManager<ApplicationUser> userManager, AppDbContext context)
        {
            var doctorsData = new List<(string Email, string Name, int SpecId, int ClinicId, string Bio, int Exp, decimal Fees)>
            {
                ("hassan@test.com", "Ahmed Hassan", 1, 1, "Expert Cardiologist with over 15 years of experience in heart surgery.", 15, 500),
                ("mona@test.com", "Mona Zaki", 2, 2, "Specialist in cosmetic dentistry and dental implants.", 8, 300),
                ("youssef@test.com", "Youssef El-Feky", 3, 3, "Dermatologist focusing on skin cancer and laser treatments.", 12, 450),
                ("laila@test.com", "Laila Elwi", 4, 4, "Neurologist specializing in brain disorders and migraines.", 20, 600),
                ("mahmoud@test.com", "Mahmoud Abdelaziz", 5, 5, "Pediatrician dedicated to infant health and vaccinations.", 10, 250),
                ("nour@test.com", "Nour El-Sherif", 6, 6, "Orthopedic surgeon specializing in sports injuries.", 18, 550),
                ("amr@test.com", "Amr Waked", 8, 7, "Psychiatrist focused on anxiety and depression treatments.", 7, 400)
            };

            foreach (var d in doctorsData)
            {
                if (await userManager.FindByEmailAsync(d.Email) == null)
                {
                    Console.WriteLine($"Seeding Doctor: {d.Email}");
                    var user = new ApplicationUser
                    {
                        UserName = d.Email,
                        Email = d.Email,
                        FullName = d.Name,
                        Gender = d.Email.Contains("mona") || d.Email.Contains("laila") ? Gender.Female : Gender.Male,
                        Address = "Egypt",
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(user, "Doctor@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "Doctor");

                        var doctor = new Doctor
                        {
                            UserId = user.Id,
                            SpecializationId = d.SpecId,
                            ClinicId = d.ClinicId,
                            About = d.Bio,
                            ExperienceYears = d.Exp,
                            Fees = d.Fees,
                            IsApproved = true,
                            Rating = 0
                        };
                        context.Doctors.Add(doctor);
                    }
                }
            }
            await context.SaveChangesAsync();
        }

        private static async Task SeedDoctorSchedulesAsync(AppDbContext context)
        {
            var doctors = await context.Doctors.Include(d => d.DoctorSchedules).ToListAsync();
            foreach (var doctor in doctors)
            {
                if (!doctor.DoctorSchedules.Any())
                {
                    Console.WriteLine($"Seeding Schedule for Doctor: {doctor.Id}");
                    var days = new List<DayOfWeek> { DayOfWeek.Sunday, DayOfWeek.Tuesday, DayOfWeek.Thursday };
                    foreach (var day in days)
                    {
                        context.DoctorSchedules.Add(new DoctorSchedule
                        {
                            DoctorId = doctor.Id,
                            DayOfWeek = day,
                            StartTime = new TimeSpan(10, 0, 0),
                            EndTime = new TimeSpan(16, 0, 0),
                            AppointmentDuration = 30
                        });
                    }
                }
            }
            await context.SaveChangesAsync();
        }

        private static async Task SeedAppointmentsAsync(AppDbContext context)
        {
            if (await context.Appointments.CountAsync() > 5) 
            {
                Console.WriteLine("Appointments already seeded, skipping.");
                return;
            }

            var doctors = await context.Doctors.ToListAsync();
            var patients = await context.Patients.ToListAsync();

            if (doctors.Count < 2 || patients.Count < 2)
            {
                Console.WriteLine($"Not enough doctors ({doctors.Count}) or patients ({patients.Count}) to seed appointments.");
                return;
            }

            Console.WriteLine($"Seeding sample appointments for {doctors.Count} doctors and {patients.Count} patients...");
            
            try 
            {
                // Seed some past completed appointments
                for (int i = 0; i < 5; i++)
                {
                    var doc = doctors[i % doctors.Count];
                    var pat = patients[i % patients.Count];
                    var date = DateTime.Now.AddDays(-(i + 1)).Date;

                    if (!await context.Appointments.AnyAsync(a => a.DoctorId == doc.Id && a.AppointmentDate == date))
                    {
                        context.Appointments.Add(new Appointment
                        {
                            DoctorId = doc.Id,
                            PatientId = pat.Id,
                            AppointmentDate = date,
                            StartTime = new TimeSpan(10, 0, 0),
                            EndTime = new TimeSpan(10, 30, 0),
                            Status = AppointmentStatus.Completed,
                            Notes = "Regular checkup completed successfully."
                        });
                    }
                }

                // Seed some future pending appointments
                for (int i = 0; i < 3; i++)
                {
                    var doc = doctors[(i + 2) % doctors.Count];
                    var pat = patients[(i + 1) % patients.Count];
                    var date = DateTime.Now.AddDays(i + 2).Date;

                    if (!await context.Appointments.AnyAsync(a => a.DoctorId == doc.Id && a.AppointmentDate == date))
                    {
                        context.Appointments.Add(new Appointment
                        {
                            DoctorId = doc.Id,
                            PatientId = pat.Id,
                            AppointmentDate = date,
                            StartTime = new TimeSpan(11, 0, 0),
                            EndTime = new TimeSpan(11, 30, 0),
                            Status = AppointmentStatus.Pending,
                            Notes = "Patient requested a follow-up session."
                        });
                    }
                }

                await context.SaveChangesAsync();
                Console.WriteLine("Successfully seeded appointments.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding appointments: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
            }
        }

        private static async Task SeedReviewsAsync(AppDbContext context)
        {
            if (await context.Reviews.CountAsync() > 3) return;

            var completedAppointments = await context.Appointments
                .Where(a => a.Status == AppointmentStatus.Completed)
                .ToListAsync();

            if (!completedAppointments.Any())
            {
                Console.WriteLine("No completed appointments found to review.");
                return;
            }

            Console.WriteLine($"Seeding sample reviews for {completedAppointments.Count} appointments...");
            try 
            {
                var random = new Random();
                foreach (var app in completedAppointments)
                {
                    if (!await context.Reviews.AnyAsync(r => r.DoctorId == app.DoctorId && r.PatientId == app.PatientId))
                    {
                        var rate = random.Next(4, 6);
                        context.Reviews.Add(new Review
                        {
                            DoctorId = app.DoctorId,
                            PatientId = app.PatientId,
                            Rate = rate,
                            Comment = rate == 5 ? "Excellent doctor, very professional!" : "Good experience, but the waiting time was a bit long.",
                            CreatedAt = DateTime.Now
                        });

                        var doctor = await context.Doctors.FindAsync(app.DoctorId);
                        if (doctor != null)
                        {
                            doctor.Rating = (decimal)rate;
                        }
                    }
                }
                await context.SaveChangesAsync();
                Console.WriteLine("Successfully seeded reviews.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding reviews: {ex.Message}");
            }
        }
    }
}
