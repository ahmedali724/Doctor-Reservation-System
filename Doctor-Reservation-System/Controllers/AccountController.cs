using Doctor_Reservation_System.Data;
using Doctor_Reservation_System.Models;
using Doctor_Reservation_System.Services;
using Doctor_Reservation_System.ViewModels.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doctor_Reservation_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly EmailService emailService;
        private readonly AppDbContext context;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            EmailService emailService,
            AppDbContext context)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.emailService = emailService;
            this.context = context;
        }

        public IActionResult Welcome()
        {
            return View();
        }

        // REGISTER GET
        public IActionResult Register()
        {
            return View();
        }


        // REGISTER POST
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(model.Role))
                {
                    ModelState.AddModelError("Role", "Role is required");
                    return View(model);
                }

                ApplicationUser user = new ApplicationUser()
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    UserName = model.Email,
                    Gender = model.Gender,
                    BirthDate = model.BirthDate,
                    Address = model.Address
                };

                var result = await userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    var roleResult = await userManager.AddToRoleAsync(user, model.Role);

                    if (!roleResult.Succeeded)
                    {
                        foreach (var item in roleResult.Errors)
                        {
                            ModelState.AddModelError("", item.Description);
                        }

                        return View(model);
                    }

                    if (model.Role == "Patient")
                    {
                        var patient = new Patient
                        {
                            UserId = user.Id,
                            BloodType = BloodType.O_Positive
                        };

                        context.Patients.Add(patient);
                        await context.SaveChangesAsync();
                    }
                    else if (model.Role == "Doctor")
                    {
                        var specializationId = await context.Specializations.Select(s => s.Id).FirstOrDefaultAsync();
                        var clinicId = await context.Clinics.Select(c => c.Id).FirstOrDefaultAsync();

                        if (specializationId > 0 && clinicId > 0)
                        {
                            var doctor = new Doctor
                            {
                                UserId = user.Id,
                                SpecializationId = specializationId,
                                ClinicId = clinicId,
                                ExperienceYears = 0,
                                Fees = 0,
                                About = string.Empty,
                                Rating = 0,
                                IsApproved = false,
                                CreatedAt = DateTime.Now
                            };

                            context.Doctors.Add(doctor);
                            await context.SaveChangesAsync();
                        }
                    }

                    await signInManager.SignInAsync(user, false);

                    return RedirectToAction("Index", "Home");
                }

                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }

            return View(model);
        }



        // LOGIN GET
        public IActionResult Login()
        {
            return View();
        }


        // LOGIN POST
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);

                if (user == null)
                {
                    ModelState.AddModelError("", "Email does not exist");

                    return View(model);
                }


                var result = await signInManager.PasswordSignInAsync(
                    user.UserName,
                    model.Password,
                    model.RememberMe,
                    false);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Incorrect Password");
            }

            return View(model);
        }

        // LOGOUT
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();

            return RedirectToAction("Login");
        }



        // ACCESS DENIED
        public IActionResult AccessDenied()
        {
            return View();
        }



        public IActionResult ForgotPassword()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);

                if (user == null)
                {
                    ModelState.AddModelError("", "Email not found");
                    return View(model);
                }

                var token = await userManager.GeneratePasswordResetTokenAsync(user);

                var encodedToken = System.Net.WebUtility.UrlEncode(token);

                var resetLink = Url.Action(
                    "ResetPassword",
                    "Account",
                    new { email = user.Email, token = token },
                    Request.Scheme);

                var body = $@"
                    <h3>Password Reset Request</h3>
                    <p>Click the link below to reset your password:</p>
                    <a href='{resetLink}'>Reset Password</a>
                 ";

                await emailService.SendEmailAsync(user.Email, "Reset Password", body);

                return View("ForgotPasswordConfirmation");
            }

            return View(model);
        }



        public IActionResult ResetPassword(string email, string token)
        {
            if (email == null || token == null)
            {
                return RedirectToAction("Login");
            }

            ResetPasswordViewModel model = new ResetPasswordViewModel()
            {
                Email = email,
                Token = token
            };

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);

                if (user == null)
                {
                    ModelState.AddModelError("", "User Not Found");

                    return View(model);
                }

                var result = await userManager.ResetPasswordAsync(
                    user,
                    model.Token,
                    model.NewPassword);


                var decodedToken = System.Net.WebUtility.UrlDecode(model.Token);
                await userManager.ResetPasswordAsync(user, decodedToken, model.NewPassword);


                if (result.Succeeded)
                {
                    return RedirectToAction("Login");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View(model);
        }
    }
}
