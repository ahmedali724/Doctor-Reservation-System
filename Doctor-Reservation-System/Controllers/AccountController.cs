using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Services;
using Doctor_Reservation_System.ViewModels.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Doctor_Reservation_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly EmailService emailService;
        private readonly AppDbContext context;
        private readonly IWebHostEnvironment env;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            EmailService emailService,
            AppDbContext context,
            IWebHostEnvironment env)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.emailService = emailService;
            this.context = context;
            this.env = env;
        }

        public IActionResult Welcome()
        {
            return View();
        }

        // ─── PATIENT REGISTER ────────────────────────────────────────────────────

        [HttpGet]
        public IActionResult RegisterPatient()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterPatient(RegisterPatientViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                Email = model.Email,
                UserName = model.Email,
                Gender = model.Gender,
                BirthDate = model.BirthDate,
                Address = model.Address
            };

            var result = await userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(model);
            }

            await userManager.AddToRoleAsync(user, "Patient");

            var patient = new Patient
            {
                UserId = user.Id,
                BloodType = model.BloodType
            };
            context.Patients.Add(patient);
            await context.SaveChangesAsync();

            await signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Profile", "Patient");
        }

        // ─── DOCTOR REGISTER ─────────────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> RegisterDoctor()
        {
            var model = new RegisterDoctorViewModel
            {
                Specializations = await GetSpecializationSelectList(),
                Clinics = await GetClinicSelectList()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterDoctor(RegisterDoctorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Specializations = await GetSpecializationSelectList();
                model.Clinics = await GetClinicSelectList();
                return View(model);
            }

            // Validate license file
            if (model.LicenseFile == null || model.LicenseFile.Length == 0)
            {
                ModelState.AddModelError("LicenseFile", "Medical license document is required.");
                model.Specializations = await GetSpecializationSelectList();
                model.Clinics = await GetClinicSelectList();
                return View(model);
            }

            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(model.LicenseFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                ModelState.AddModelError("LicenseFile", "Only PDF, JPG, and PNG files are allowed.");
                model.Specializations = await GetSpecializationSelectList();
                model.Clinics = await GetClinicSelectList();
                return View(model);
            }

            const long maxFileSize = 5 * 1024 * 1024; // 5 MB
            if (model.LicenseFile.Length > maxFileSize)
            {
                ModelState.AddModelError("LicenseFile", "File size must not exceed 5 MB.");
                model.Specializations = await GetSpecializationSelectList();
                model.Clinics = await GetClinicSelectList();
                return View(model);
            }

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                Email = model.Email,
                UserName = model.Email,
                Gender = model.Gender,
                BirthDate = model.BirthDate,
                Address = model.Address
            };

            var result = await userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                model.Specializations = await GetSpecializationSelectList();
                model.Clinics = await GetClinicSelectList();
                return View(model);
            }

            await userManager.AddToRoleAsync(user, "Doctor");

            // Save license file
            var uploadsFolder = Path.Combine(env.WebRootPath, "uploads", "licenses");
            Directory.CreateDirectory(uploadsFolder);
            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.LicenseFile.CopyToAsync(stream);
            }

            var doctor = new Doctor
            {
                UserId = user.Id,
                SpecializationId = model.SpecializationId,
                ClinicId = model.ClinicId,
                ExperienceYears = model.ExperienceYears,
                Fees = model.Fees,
                About = model.About ?? string.Empty,
                Rating = 0,
                LicenseFile = "/uploads/licenses/" + uniqueFileName,
                IsApproved = false,
                CreatedAt = DateTime.Now
            };
            context.Doctors.Add(doctor);
            await context.SaveChangesAsync();

            await signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("PendingApproval", "Doctor");
        }

        // ─── LEGACY REGISTER (kept for backward compatibility, redirects to patient) ──

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Only allow Patient and Doctor roles from public registration
            if (model.Role != "Patient" && model.Role != "Doctor")
            {
                ModelState.AddModelError("Role", "Invalid role selected.");
                return View(model);
            }

            if (model.Role == "Patient")
            {
                var patientModel = new RegisterPatientViewModel
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Password = model.Password,
                    ConfirmPassword = model.ConfirmPassword,
                    Gender = model.Gender,
                    BirthDate = model.BirthDate,
                    Address = model.Address,
                    BloodType = BloodType.O_Positive
                };
                // Re-validate and process as patient
                var user = new ApplicationUser
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    UserName = model.Email,
                    Gender = model.Gender,
                    BirthDate = model.BirthDate,
                    Address = model.Address
                };
                var result = await userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View(model);
                }
                await userManager.AddToRoleAsync(user, "Patient");
                context.Patients.Add(new Patient { UserId = user.Id, BloodType = BloodType.O_Positive });
                await context.SaveChangesAsync();
                await signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Profile", "Patient");
            }

            // Doctor: redirect to dedicated doctor registration
            return RedirectToAction(nameof(RegisterDoctor));
        }

        // ─── LOGIN ────────────────────────────────────────────────────────────────

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Email does not exist.");
                return View(model);
            }

            var result = await signInManager.PasswordSignInAsync(
                user.UserName!,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Incorrect password.");
                return View(model);
            }

            // Role-based redirect after login
            if (await userManager.IsInRoleAsync(user, "Admin"))
                return RedirectToAction("Dashboard", "Admin");

            if (await userManager.IsInRoleAsync(user, "Doctor"))
            {
                var doctor = await context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);
                if (doctor != null && !doctor.IsApproved)
                    return RedirectToAction("PendingApproval", "Doctor");
                return RedirectToAction("Dashboard", "Doctor");
            }

            if (await userManager.IsInRoleAsync(user, "Patient"))
                return RedirectToAction("Profile", "Patient");

            return RedirectToAction("Index", "Home");
        }

        // ─── EXTERNAL LOGIN (Google) ──────────────────────────────────────────────

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            if (remoteError != null)
            {
                ModelState.AddModelError("", $"Error from external provider: {remoteError}");
                return RedirectToAction(nameof(Login));
            }

            var info = await signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return RedirectToAction(nameof(Login));

            // Returning user — sign them straight in
            var result = await signInManager.ExternalLoginSignInAsync(
                info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

            if (result.Succeeded)
            {
                var existingUser = await userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
                return await RedirectByRole(existingUser!);
            }

            // New user — pre-fill their details from Google claims
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var name  = info.Principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

            var model = new ExternalLoginViewModel
            {
                Email         = email ?? string.Empty,
                FullName      = name,
                ProviderKey   = info.ProviderKey,
                LoginProvider = info.LoginProvider
            };

            return View("ExternalLogin", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteExternalLogin(ExternalLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View("ExternalLogin", model);

            // Create new user if they don't already have a local account
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    FullName       = model.FullName,
                    Email          = model.Email,
                    UserName       = model.Email,
                    Gender         = model.Gender,
                    BirthDate      = model.BirthDate,
                    Address        = model.Address,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    foreach (var error in createResult.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View("ExternalLogin", model);
                }

                await userManager.AddToRoleAsync(user, "Patient");

                context.Patients.Add(new Patient
                {
                    UserId    = user.Id,
                    BloodType = model.BloodType ?? Doctor_Reservation_System.Models.BloodType.O_Positive
                });
                await context.SaveChangesAsync();
            }

            // Link the Google login to the account
            var loginInfo = new UserLoginInfo(
                model.LoginProvider ?? "Google",
                model.ProviderKey   ?? string.Empty,
                model.LoginProvider ?? "Google");

            await userManager.AddLoginAsync(user, loginInfo);
            await signInManager.SignInAsync(user, isPersistent: false);

            return RedirectToAction("Profile", "Patient");
        }

        // ─── LOGOUT ───────────────────────────────────────────────────────────────

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // ─── ACCESS DENIED ────────────────────────────────────────────────────────

        public IActionResult AccessDenied()
        {
            return View();
        }

        // ─── FORGOT PASSWORD ──────────────────────────────────────────────────────

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Email not found.");
                return View(model);
            }

            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            var resetLink = Url.Action(
                "ResetPassword",
                "Account",
                new { email = user.Email, token },
                Request.Scheme);

            var body = $@"
                <h3>Password Reset Request</h3>
                <p>Click the link below to reset your password:</p>
                <a href='{resetLink}'>Reset Password</a>
            ";

            await emailService.SendEmailAsync(user.Email!, "Reset Password", body);
            return View("ForgotPasswordConfirmation");
        }

        // ─── RESET PASSWORD ───────────────────────────────────────────────────────

        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
                return RedirectToAction("Login");

            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "User not found.");
                return View(model);
            }

            // Single call — use the token exactly as received from the email link
            var result = await userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
                return RedirectToAction("Login");

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // ─── HELPERS ──────────────────────────────────────────────────────────────

        private async Task<IActionResult> RedirectByRole(ApplicationUser user)
        {
            if (await userManager.IsInRoleAsync(user, "Admin"))
                return RedirectToAction("Dashboard", "Admin");

            if (await userManager.IsInRoleAsync(user, "Doctor"))
            {
                var doctor = await context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);
                if (doctor != null && !doctor.IsApproved)
                    return RedirectToAction("PendingApproval", "Doctor");
                return RedirectToAction("Dashboard", "Doctor");
            }

            if (await userManager.IsInRoleAsync(user, "Patient"))
                return RedirectToAction("Profile", "Patient");

            return RedirectToAction("Index", "Home");
        }

        private async Task<IEnumerable<SelectListItem>> GetSpecializationSelectList()
        {
            var specs = await context.Specializations.AsNoTracking().ToListAsync();
            return specs.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name });
        }

        private async Task<IEnumerable<SelectListItem>> GetClinicSelectList()
        {
            var clinics = await context.Clinics.AsNoTracking().ToListAsync();
            return clinics.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name });
        }
    }
}
