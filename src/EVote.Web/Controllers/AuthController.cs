using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EVote.Core.Entities;
using EVote.Application.DTOs.UserDtos;
using EVote.Application.DTOs.AuthDtos;
using EVote.Application.Services;
using System.Security.Claims;

namespace EVote.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AuthController> _logger;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<AuthController> logger,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _logger = logger;
            _configuration = configuration;
        }

        // GET: /Auth/Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Your account has been deactivated. Please contact support.");
                return View(model);
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (result.Succeeded)
            {
                // Update last login
                user.LastLoginDate = DateTime.UtcNow;
                user.LastLoginIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userManager.UpdateAsync(user);

                _logger.LogInformation("User {Email} logged in at {Time}", user.Email, DateTime.UtcNow);
                
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                
                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("User {Email} account locked out", user.Email);
                ModelState.AddModelError(string.Empty, "Account locked out. Please try again later or contact support.");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }

            return View(model);
        }

        // GET: /Auth/Register
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register(string? companyId = null)
        {
            ViewBag.CompanyId = companyId;
            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!model.AcceptTerms || !model.AcceptPrivacyPolicy)
            {
                ModelState.AddModelError(string.Empty, "You must accept the terms and privacy policy.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                Email = model.Email,
                UserName = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                MiddleName = model.MiddleName,
                PhoneNumber = model.PhoneNumber,
                Country = model.Country,
                CompanyId = model.CompanyId,
                EmployeeId = model.EmployeeId,
                Department = model.Department,
                JobTitle = model.JobTitle,
                HasAcceptedTerms = model.AcceptTerms,
                TermsAcceptedDate = DateTime.UtcNow,
                HasAcceptedPrivacyPolicy = model.AcceptPrivacyPolicy,
                PrivacyPolicyAcceptedDate = DateTime.UtcNow,
                VerificationStatus = VerificationStatus.Pending
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                // Assign default role
                await _userManager.AddToRoleAsync(user, "Voter");

                _logger.LogInformation("New user {Email} registered at {Time}", user.Email, DateTime.UtcNow);

                // Send email confirmation
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var callbackUrl = Url.Action("ConfirmEmail", "Auth", new { userId = user.Id, token = token }, protocol: Request.Scheme);
                
                // TODO: Send confirmation email
                
                TempData["SuccessMessage"] = "Registration successful! Please check your email to confirm your account.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: /Auth/VoterRegistration
        [HttpGet]
        [AllowAnonymous]
        public IActionResult VoterRegistration(int companyId)
        {
            var model = new VoterRegistrationDto { CompanyId = companyId };
            return View(model);
        }

        // POST: /Auth/VoterRegistration
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VoterRegistration(VoterRegistrationDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!model.AcceptTerms || !model.AcceptPrivacyPolicy)
            {
                ModelState.AddModelError(string.Empty, "You must accept the terms and privacy policy.");
                return View(model);
            }

            // Verify company exists
            var company = await _userManager.Users
                .Where(u => u.CompanyId == model.CompanyId)
                .Select(u => u.Company)
                .FirstOrDefaultAsync();

            if (company == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid company. Please contact your organization.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                Email = model.Email,
                UserName = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                MiddleName = model.MiddleName,
                PhoneNumber = model.PhoneNumber,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Address = model.Address,
                City = model.City,
                State = model.State,
                Country = model.Country,
                PostalCode = model.PostalCode,
                CompanyId = model.CompanyId,
                EmployeeId = model.EmployeeId,
                Department = model.Department,
                JobTitle = model.JobTitle,
                HasAcceptedTerms = model.AcceptTerms,
                TermsAcceptedDate = DateTime.UtcNow,
                HasAcceptedPrivacyPolicy = model.AcceptPrivacyPolicy,
                PrivacyPolicyAcceptedDate = DateTime.UtcNow,
                VerificationStatus = VerificationStatus.Pending
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Voter");
                
                _logger.LogInformation("New voter {Email} registered for company {CompanyId} at {Time}", 
                    user.Email, model.CompanyId, DateTime.UtcNow);

                TempData["SuccessMessage"] = "Registration successful! Your account is pending verification by your organization.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: /Auth/ConfirmEmail
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return View("Error");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return View("Error");

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Email confirmed successfully!";
                return RedirectToAction("Login");
            }

            TempData["ErrorMessage"] = "Error confirming email.";
            return View("Error");
        }

        // GET: /Auth/ForgotPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: /Auth/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError(string.Empty, "Please enter your email.");
                return View();
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                // Don't reveal user existence
                TempData["SuccessMessage"] = "If an account exists with that email, you will receive a password reset link.";
                return RedirectToAction("Login");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var callbackUrl = Url.Action("ResetPassword", "Auth", new { token = token }, protocol: Request.Scheme);
            
            // TODO: Send password reset email
            
            TempData["SuccessMessage"] = "If an account exists with that email, you will receive a password reset link.";
            return RedirectToAction("Login");
        }

        // GET: /Auth/ResetPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
                return View("Error");

            var model = new ResetPasswordDto { Token = token };
            return View(model);
        }

        // POST: /Auth/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                TempData["SuccessMessage"] = "Password reset successful!";
                return RedirectToAction("Login");
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password reset successful!";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // POST: /Auth/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out at {Time}", DateTime.UtcNow);
            return RedirectToAction("Index", "Home");
        }

        // GET: /Auth/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
