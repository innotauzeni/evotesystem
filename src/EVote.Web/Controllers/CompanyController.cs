using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EVote.Core.Entities;
using EVote.Application.DTOs.CompanyDtos;
using EVote.Application.DTOs.UserDtos;
using EVote.Core.Interfaces;
using EVote.Web.Models;

namespace EVote.Web.Controllers
{
    [Authorize]
    public class CompanyController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICompanyRepository _companyRepository;
        private readonly IElectionRepository _electionRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CompanyController> _logger;

        public CompanyController(
            UserManager<ApplicationUser> userManager,
            ICompanyRepository companyRepository,
            IElectionRepository electionRepository,
            IConfiguration configuration,
            ILogger<CompanyController> logger)
        {
            _userManager = userManager;
            _companyRepository = companyRepository;
            _electionRepository = electionRepository;
            _configuration = configuration;
            _logger = logger;
        }

        // GET: /Company/Index
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            // Company admins see their company
            if (user.CompanyId.HasValue)
            {
                var company = await _companyRepository.GetByIdAsync(user.CompanyId.Value);
                if (company == null)
                    return NotFound();

                var elections = await _electionRepository.GetElectionsByCompanyAsync(user.CompanyId.Value);
                var activeElections = elections.Count(e => e.IsActive);
                var totalUsers = await _companyRepository.GetTotalUsersCountAsync(user.CompanyId.Value);

                var model = new CompanyDashboardViewModel
                {
                    CompanyId = company.Id.ToString(),
                    CompanyName = company.Name,
                    TotalUsers = totalUsers,
                    ActiveElections = activeElections,
                    CompletedElections = elections.Count(e => !e.IsActive),
                    Elections = elections.Select(e => new EVote.Application.DTOs.ElectionDtos.ElectionDto
                    {
                        Id = e.Id,
                        Title = e.Title,
                        Description = e.Description,
                        StartDate = e.StartDate,
                        EndDate = e.EndDate,
                        IsActive = e.IsActive,
                        IsPublished = e.IsPublished
                    }).ToList()
                };

                return View(model);
            }

            // Super admin - see all companies
            if (User.IsInRole("SuperAdmin"))
            {
                var companies = await _companyRepository.GetAllAsync();
                return View("AdminIndex", companies);
            }

            // No company - redirect to registration
            return RedirectToAction("Register", "Company");
        }

        // GET: /Company/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            // Company admins see their company dashboard
            if (user.CompanyId.HasValue)
            {
                var company = await _companyRepository.GetByIdAsync(user.CompanyId.Value);
                if (company == null)
                    return NotFound();

                var elections = await _electionRepository.GetElectionsByCompanyAsync(user.CompanyId.Value);
                var activeElections = elections.Count(e => e.IsActive);
                var totalUsers = await _companyRepository.GetTotalUsersCountAsync(user.CompanyId.Value);

                var model = new CompanyDashboardViewModel
                {
                    CompanyId = company.Id.ToString(),
                    CompanyName = company.Name,
                    TotalUsers = totalUsers,
                    ActiveElections = activeElections,
                    CompletedElections = elections.Count(e => !e.IsActive),
                    Elections = elections.Select(e => new EVote.Application.DTOs.ElectionDtos.ElectionDto
                    {
                        Id = e.Id,
                        Title = e.Title,
                        Description = e.Description,
                        StartDate = e.StartDate,
                        EndDate = e.EndDate,
                        IsActive = e.IsActive,
                        IsPublished = e.IsPublished
                    }).ToList()
                };

                return View(model);
            }

            // No company - redirect to registration
            return RedirectToAction("Register", "Company");
        }

        // GET: /Company/Register
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            CreateCompanyDto model =new CreateCompanyDto();
            return View(model);
        }

        // POST: /Company/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(CreateCompanyDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var company = new Company
            {
                Name = model.Name,
                Description = model.Description,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                WebsiteUrl = model.WebsiteUrl,
                Address = model.Address,
                City = model.City,
                State = model.State,
                Country = model.Country,
                PostalCode = model.PostalCode,
                Industry = model.Industry,
                EmployeeCount = model.EmployeeCount,
                TaxId = model.TaxId,
                ExternalId = model.ExternalId,
                ContactPersonName = model.ContactPersonName,
                ContactPersonEmail = model.ContactPersonEmail,
                ContactPersonPhone = model.ContactPersonPhone,
                UseExternalVerification = model.UseExternalVerification,
                VerificationApiUrl = model.VerificationApiUrl,
                VerificationApiKey = model.VerificationApiKey,
                PrimaryColor = model.PrimaryColor ?? "#007bff",
                SecondaryColor = model.SecondaryColor ?? "#6c757d",
                OnboardingStatus = OnboardingStatus.InProgress,
                OnboardingStep = 1,
                IsActive = true
            };

            await _companyRepository.AddAsync(company);
            await _companyRepository.SaveChangesAsync();

            _logger.LogInformation("New company {CompanyName} registered at {Time}", company.Name, DateTime.UtcNow);

            // Create admin user for the company
            var adminUser = new ApplicationUser
            {
                Email = model.Email,
                UserName = model.Email,
                FirstName = model.ContactPersonName?.Split(' ')[0] ?? "Admin",
                LastName = model.ContactPersonName?.Split(' ').Length > 1 
                    ? string.Join(" ", model.ContactPersonName.Split(' ').Skip(1)) 
                    : "",
                CompanyId = company.Id,
                VerificationStatus = VerificationStatus.Verified,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(adminUser, model.Email + "Password123!");
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(adminUser, "CompanyAdmin");
                await _userManager.AddToRoleAsync(adminUser, "Voter");
            }

            TempData["SuccessMessage"] = "Company registered successfully! Please complete the onboarding process.";
            return RedirectToAction("Onboarding", new { id = company.Id });
        }

        // GET: /Company/Onboarding/5
        [HttpGet]
        public async Task<IActionResult> Onboarding(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var company = await _companyRepository.GetByIdAsync(id);
            if (company == null)
                return NotFound();

            // Check if user belongs to this company or is super admin
            if (user.CompanyId != id && !User.IsInRole("SuperAdmin"))
                return Forbid();

            var model = new OnboardingViewModel
            {
                Company = company,
                CurrentStep = company.OnboardingStep ?? 1,
                TotalSteps = 5
            };

            return View(model);
        }

        // POST: /Company/CompleteOnboarding
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteOnboarding(CompleteOnboardingDto model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Json(new { success = false, message = "Unauthorized" });

            var company = await _companyRepository.GetByIdAsync(model.CompanyId);
            if (company == null)
                return Json(new { success = false, message = "Company not found" });

            // Update step data based on step number
            switch (model.CurrentStep)
            {
                case 5: // Complete
                    company.OnboardingStatus = OnboardingStatus.Completed;
                    company.OnboardingCompletedDate = DateTime.UtcNow;
                    break;
            }

            company.OnboardingStep = model.CurrentStep + 1;
            await _companyRepository.SaveChangesAsync();

            return Json(new { success = true, nextStep = company.OnboardingStep });
        }

        // GET: /Company/OnboardingProgress/5
        public async Task<IActionResult> OnboardingProgress(int id)
        {
            var company = await _companyRepository.GetByIdAsync(id);
            if (company == null)
                return NotFound();

            var currentStep = company.OnboardingStep ?? 1;
            
            return Json(new { 
                currentStep = currentStep, 
                steps = new[] {
                    new { stepNumber = 1, stepName = "Basic Information", isCompleted = currentStep > 1 },
                    new { stepNumber = 2, stepName = "Branding & Settings", isCompleted = currentStep > 2 },
                    new { stepNumber = 3, stepName = "Verification Setup", isCompleted = currentStep > 3 },
                    new { stepNumber = 4, stepName = "Team Members", isCompleted = currentStep > 4 },
                    new { stepNumber = 5, stepName = "Ready to Start", isCompleted = company.OnboardingStatus == OnboardingStatus.Completed }
                }
            });
        }

        // GET: /Company/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var company = await _companyRepository.GetByIdAsync(id);
            if (company == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user?.CompanyId != id && !User.IsInRole("SuperAdmin"))
                return Forbid();

            var model = new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                Description = company.Description,
                Email = company.Email,
                PhoneNumber = company.PhoneNumber,
                WebsiteUrl = company.WebsiteUrl,
                Address = company.Address,
                City = company.City,
                State = company.State,
                Country = company.Country,
                PostalCode = company.PostalCode,
                Industry = company.Industry,
                PrimaryColor = company.PrimaryColor,
                SecondaryColor = company.SecondaryColor,
                ContactPersonName = company.ContactPersonName,
                ContactPersonEmail = company.ContactPersonEmail,
                ContactPersonPhone = company.ContactPersonPhone
            };

            return View(model);
        }

        // POST: /Company/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CompanyDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var company = await _companyRepository.GetByIdAsync(model.Id);
            if (company == null)
                return NotFound();

            company.Name = model.Name;
            company.Description = model.Description;
            company.Email = model.Email;
            company.PhoneNumber = model.PhoneNumber;
            company.WebsiteUrl = model.WebsiteUrl;
            company.Address = model.Address;
            company.City = model.City;
            company.State = model.State;
            company.Country = model.Country;
            company.PostalCode = model.PostalCode;
            company.Industry = model.Industry;
            company.PrimaryColor = model.PrimaryColor;
            company.SecondaryColor = model.SecondaryColor;
            company.ContactPersonName = model.ContactPersonName;
            company.ContactPersonEmail = model.ContactPersonEmail;
            company.ContactPersonPhone = model.ContactPersonPhone;

            await _companyRepository.SaveChangesAsync();

            TempData["SuccessMessage"] = "Company updated successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Company/Users/5
        public async Task<IActionResult> Users(int id)
        {
            var company = await _companyRepository.GetByIdAsync(id);
            if (company == null)
                return NotFound();

            var users = await _userManager.Users
                .Where(u => u.CompanyId == id)
                .OrderBy(u => u.LastName)
                .ToListAsync();

            var userDtos = new List<UserDto>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                userDtos.Add(new UserDto
                {
                    Id = u.Id,
                    Email = u.Email,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    CompanyId = u.CompanyId,
                    CompanyName = company.Name,
                    Department = u.Department,
                    JobTitle = u.JobTitle,
                    VerificationStatus = u.VerificationStatus.ToString(),
                    IsActive = u.IsActive,
                    Roles = roles.ToList()
                });
            }

            return View(userDtos);
        }

        // POST: /Company/VerifyUser
        [HttpPost]
        public async Task<IActionResult> VerifyUser(string userId, bool approved, string? notes)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Json(new { success = false, message = "User not found" });

            user.VerificationStatus = approved ? VerificationStatus.Verified : VerificationStatus.Rejected;
            user.VerificationDate = DateTime.UtcNow;
            user.VerificationNotes = notes;
            user.VerifiedBy = (await _userManager.GetUserAsync(User))?.Id;

            await _userManager.UpdateAsync(user);

            return Json(new { success = true });
        }

        // POST: /Company/BulkImportVoters
        [HttpPost]
        public async Task<IActionResult> BulkImportVoters(BulkVoterImportDto model)
        {
            var company = await _companyRepository.GetByIdAsync(model.CompanyId);
            if (company == null)
                return Json(new { success = false, message = "Company not found" });

            var result = new BulkImportResultDto();
            var defaultPassword = _configuration["DefaultUserPassword"] ?? "Password123!";

            foreach (var voter in model.Voters)
            {
                try
                {
                    var existingUser = await _userManager.FindByEmailAsync(voter.Email);
                    if (existingUser != null)
                    {
                        result.Errors.Add($"Email {voter.Email} already exists");
                        result.FailedImports++;
                        continue;
                    }

                    var user = new ApplicationUser
                    {
                        Email = voter.Email,
                        UserName = voter.Email,
                        FirstName = voter.FirstName,
                        LastName = voter.LastName,
                        CompanyId = model.CompanyId,
                        EmployeeId = voter.EmployeeId,
                        Department = voter.Department,
                        JobTitle = voter.JobTitle,
                        PhoneNumber = voter.PhoneNumber,
                        VerificationStatus = VerificationStatus.Verified,
                        IsActive = true
                    };

                    var createResult = await _userManager.CreateAsync(user, defaultPassword);
                    if (createResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(user, "Voter");
                        result.SuccessfulImports++;
                        result.SuccessEmails.Add(voter.Email);
                    }
                    else
                    {
                        result.Errors.Add($"Failed to create {voter.Email}: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                        result.FailedImports++;
                    }
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Error creating {voter.Email}: {ex.Message}");
                    result.FailedImports++;
                }
            }

            result.TotalRows = model.Voters.Count;
            return Json(result);
        }
    }
}
