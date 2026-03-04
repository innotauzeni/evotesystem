using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EVote.Core.Entities;
using EVote.Application.DTOs.CandidateDtos;
using EVote.Core.Interfaces;
using System.Text;

namespace EVote.Web.Controllers
{
    [Authorize]
    public class CandidateController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICandidateRepository _candidateRepository;
        private readonly IElectionRepository _electionRepository;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<CandidateController> _logger;

        public CandidateController(
            UserManager<ApplicationUser> userManager,
            ICandidateRepository candidateRepository,
            IElectionRepository electionRepository,
            IWebHostEnvironment environment,
            ILogger<CandidateController> logger)
        {
            _userManager = userManager;
            _candidateRepository = candidateRepository;
            _electionRepository = electionRepository;
            _environment = environment;
            _logger = logger;
        }

        // GET: /Candidate/Index
        public async Task<IActionResult> Index(int? electionId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            // If no electionId provided, redirect to elections page
            if (!electionId.HasValue)
            {
                return RedirectToAction("Index", "Election");
            }

            var election = await _electionRepository.GetByIdAsync(electionId.Value);
            if (election == null)
                return NotFound();

            // Check access
            if (user.CompanyId != election.CompanyId && !User.IsInRole("SuperAdmin"))
                return Forbid();

            var candidates = await _candidateRepository.GetCandidatesByElectionAsync(electionId.Value);
            var totalVotes = await _electionRepository.GetTotalVotesAsync(electionId.Value);

            var viewModel = new CandidateIndexViewModel
            {
                Election = election,
                Candidates = candidates,
                TotalVotes = totalVotes
            };

            return View(viewModel);
        }

        // GET: /Candidate/Create
        [HttpGet]
        public async Task<IActionResult> Create(int electionId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null)
                return NotFound();

            if (user.CompanyId != election.CompanyId && !User.IsInRole("SuperAdmin"))
                return Forbid();

            var model = new CreateCandidateDto { ElectionId = electionId };
            return View(model);
        }

        // POST: /Candidate/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCandidateDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var election = await _electionRepository.GetByIdAsync(model.ElectionId);
            if (election == null)
                return NotFound();

            var candidate = new Candidate
            {
                Name = model.Name,
                Description = model.Description,
                ElectionId = model.ElectionId,
                HighestQualification = model.HighestQualification,
                Institution = model.Institution,
                GraduationYear = model.GraduationYear,
                CurrentPosition = model.CurrentPosition,
                CurrentOrganization = model.CurrentOrganization,
                YearsOfExperience = model.YearsOfExperience,
                ProfessionalBackground = model.ProfessionalBackground,
                PoliticalAffiliation = model.PoliticalAffiliation,
                PreviousPositions = model.PreviousPositions,
                Achievements = model.Achievements,
                VisionStatement = model.VisionStatement,
                CampaignSlogan = model.CampaignSlogan,
                WebsiteUrl = model.WebsiteUrl,
                SocialMediaLinks = model.SocialMediaLinks,
                Status = CandidateStatus.Pending
            };

            // Handle photo upload
            if (model.Photo != null && model.Photo.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "candidates");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Photo.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.Photo.CopyToAsync(fileStream);
                }

                candidate.PhotoUrl = $"/uploads/candidates/{uniqueFileName}";
            }

            await _candidateRepository.AddAsync(candidate);
            await _candidateRepository.SaveChangesAsync();

            _logger.LogInformation("New candidate {CandidateName} created for election {ElectionId}", candidate.Name, model.ElectionId);

            TempData["SuccessMessage"] = "Candidate created successfully!";
            return RedirectToAction("Index", new { electionId = model.ElectionId });
        }

        // GET: /Candidate/Import
        [HttpGet]
        public async Task<IActionResult> Import(int electionId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            ViewBag.ElectionId = electionId;
            return View();
        }

        // GET: /Candidate/DownloadTemplate
        [HttpGet]
        public IActionResult DownloadTemplate()
        {
            var csvContent = "Name,Description,Highest Qualification,Institution,Graduation Year,Current Position,Current Organization,Years of Experience,Professional Background,Political Affiliation,Previous Positions,Achievements,Vision Statement,Campaign Slogan,Website URL,Social Media Links\n" +
                           "\"John Doe\",\"Experienced leader with 10 years in management\",\"MBA\",\"Harvard Business School\",\"2015\",\"CEO\",\"Tech Corp\",\"10\",\"Technology and business management\",\"Independent\",\"CTO at StartupXYZ\",\"Led company to 300% growth\",\"To innovate and lead with integrity\",\"Innovation for All\",\"https://johndoe.com\",\"Twitter: @johndoe, LinkedIn: /in/johndoe\"\n" +
                           "\"Jane Smith\",\"Community advocate and public servant\",\"Masters in Public Administration\",\"State University\",\"2018\",\"Director\",\"City Council\",\"8\",\"Public administration and community development\",\"Democratic Party\",\"Assistant Director at Municipal Office\",\"Implemented 5 major community programs\",\"Building stronger communities together\",\"Community First\",\"https://janesmith.org\",\"Facebook: /janesmith, Instagram: @janesmith\"\n" +
                           "\"Mike Johnson\",\"Environmental scientist and policy expert\",\"PhD Environmental Science\",\"Green University\",\"2012\",\"Research Director\",\"EcoSolutions\",\"12\",\"Environmental research and policy development\",\"Green Party\",\"Senior Researcher at Environmental Institute\",\"Published 25+ research papers on climate change\",\"Sustainable future for all\",\"Green Tomorrow\",\"https://mikejohnson.eco\",\"Twitter: @mikejohnson_eco\"";

            var bytes = System.Text.Encoding.UTF8.GetBytes(csvContent);
            return File(bytes, "text/csv", "candidate_import_template.csv");
        }

        // POST: /Candidate/Import
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import(IFormFile file, int electionId)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Please select a file to upload.";
                return View();
            }

            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null)
                return NotFound();

            var result = new ImportResultDto();
            var extension = Path.GetExtension(file.FileName).ToLower();

            try
            {
                if (extension == ".csv")
                {
                    result = await ProcessCsvImport(file, electionId);
                }
                else if (extension == ".xlsx" || extension == ".xls")
                {
                    result = await ProcessExcelImport(file, electionId);
                }
                else
                {
                    TempData["ErrorMessage"] = "Invalid file format. Please upload a CSV or Excel file.";
                    return View();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing candidates");
                TempData["ErrorMessage"] = "Error processing file: " + ex.Message;
                return View();
            }

            TempData["SuccessMessage"] = $"Successfully imported {result.SuccessfulImports} out of {result.TotalRows} candidates.";
            if (result.Errors.Any())
            {
                TempData["ErrorMessage"] = "Errors: " + string.Join(", ", result.Errors.Take(5));
            }

            return RedirectToAction("Index", new { electionId });
        }

        private async Task<ImportResultDto> ProcessCsvImport(IFormFile file, int electionId)
        {
            var result = new ImportResultDto();
            using var reader = new StreamReader(file.OpenReadStream());
            
            // Skip header row
            await reader.ReadLineAsync();

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Parse CSV line properly handling quoted fields
                var columns = ParseCsvLine(line);
                if (columns.Length < 1 || string.IsNullOrWhiteSpace(columns[0]))
                {
                    result.Errors.Add("Name is required");
                    result.FailedImports++;
                    continue;
                }

                try
                {
                    var candidate = new Candidate
                    {
                        Name = columns[0],
                        Description = columns.Length > 1 ? columns[1] : null,
                        HighestQualification = columns.Length > 2 ? columns[2] : null,
                        Institution = columns.Length > 3 ? columns[3] : null,
                        GraduationYear = columns.Length > 4 && int.TryParse(columns[4], out int gradYear) ? gradYear : null,
                        CurrentPosition = columns.Length > 5 ? columns[5] : null,
                        CurrentOrganization = columns.Length > 6 ? columns[6] : null,
                        YearsOfExperience = columns.Length > 7 && int.TryParse(columns[7], out int experience) ? experience : null,
                        ProfessionalBackground = columns.Length > 8 ? columns[8] : null,
                        PoliticalAffiliation = columns.Length > 9 ? columns[9] : null,
                        PreviousPositions = columns.Length > 10 ? columns[10] : null,
                        Achievements = columns.Length > 11 ? columns[11] : null,
                        VisionStatement = columns.Length > 12 ? columns[12] : null,
                        CampaignSlogan = columns.Length > 13 ? columns[13] : null,
                        WebsiteUrl = columns.Length > 14 ? columns[14] : null,
                        SocialMediaLinks = columns.Length > 15 ? columns[15] : null,
                        ElectionId = electionId,
                        Status = CandidateStatus.Pending
                    };

                    await _candidateRepository.AddAsync(candidate);
                    result.SuccessfulImports++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Error creating candidate '{columns[0]}': {ex.Message}");
                    result.FailedImports++;
                }
            }

            await _candidateRepository.SaveChangesAsync();
            result.TotalRows = result.SuccessfulImports + result.FailedImports;
            return result;
        }

        private string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;
            
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        // Escaped quote
                        current.Append('"');
                        i++; // Skip next quote
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
            
            result.Add(current.ToString().Trim());
            return result.ToArray();
        }

        private async Task<ImportResultDto> ProcessExcelImport(IFormFile file, int electionId)
        {
            // For simplicity, treat Excel same as CSV for now
            // In production, use EPPlus or similar library
            return await ProcessCsvImport(file, electionId);
        }

        // GET: /Candidate/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var candidate = await _candidateRepository.GetByIdAsync(id);
            if (candidate == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var election = await _electionRepository.GetByIdAsync(candidate.ElectionId);
            if (user.CompanyId != election?.CompanyId && !User.IsInRole("SuperAdmin"))
                return Forbid();

            var model = new CandidateDto
            {
                Id = candidate.Id,
                Name = candidate.Name,
                Description = candidate.Description,
                PhotoUrl = candidate.PhotoUrl,
                ElectionId = candidate.ElectionId,
                HighestQualification = candidate.HighestQualification,
                Institution = candidate.Institution,
                GraduationYear = candidate.GraduationYear,
                CurrentPosition = candidate.CurrentPosition,
                CurrentOrganization = candidate.CurrentOrganization,
                YearsOfExperience = candidate.YearsOfExperience,
                ProfessionalBackground = candidate.ProfessionalBackground,
                PoliticalAffiliation = candidate.PoliticalAffiliation,
                PreviousPositions = candidate.PreviousPositions,
                Achievements = candidate.Achievements,
                VisionStatement = candidate.VisionStatement,
                CampaignSlogan = candidate.CampaignSlogan,
                WebsiteUrl = candidate.WebsiteUrl,
                SocialMediaLinks = candidate.SocialMediaLinks,
                Status = candidate.Status.ToString()
            };

            return View(model);
        }

        // POST: /Candidate/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CandidateDto model, IFormFile? photo)
        {
            if (!ModelState.IsValid)
                return View(model);

            var candidate = await _candidateRepository.GetByIdAsync(model.Id);
            if (candidate == null)
                return NotFound();

            candidate.Name = model.Name;
            candidate.Description = model.Description;
            candidate.HighestQualification = model.HighestQualification;
            candidate.Institution = model.Institution;
            candidate.GraduationYear = model.GraduationYear;
            candidate.CurrentPosition = model.CurrentPosition;
            candidate.CurrentOrganization = model.CurrentOrganization;
            candidate.YearsOfExperience = model.YearsOfExperience;
            candidate.ProfessionalBackground = model.ProfessionalBackground;
            candidate.PoliticalAffiliation = model.PoliticalAffiliation;
            candidate.PreviousPositions = model.PreviousPositions;
            candidate.Achievements = model.Achievements;
            candidate.VisionStatement = model.VisionStatement;
            candidate.CampaignSlogan = model.CampaignSlogan;
            candidate.WebsiteUrl = model.WebsiteUrl;
            candidate.SocialMediaLinks = model.SocialMediaLinks;

            // Handle photo upload
            if (photo != null && photo.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "candidates");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(photo.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(fileStream);
                }

                candidate.PhotoUrl = $"/uploads/candidates/{uniqueFileName}";
            }

            _candidateRepository.Update(candidate);
            await _candidateRepository.SaveChangesAsync();

            TempData["SuccessMessage"] = "Candidate updated successfully!";
            return RedirectToAction("Index", new { electionId = model.ElectionId });
        }

        // POST: /Candidate/Approve/5
        [HttpPost]
        public async Task<IActionResult> Approve(int id, bool approved)
        {
            var candidate = await _candidateRepository.GetByIdAsync(id);
            if (candidate == null)
                return Json(new { success = false, message = "Candidate not found" });

            candidate.Status = approved ? CandidateStatus.Approved : CandidateStatus.Rejected;
            if (approved)
            {
                candidate.ApprovedDate = DateTime.UtcNow;
                candidate.ApprovedBy = (await _userManager.GetUserAsync(User))?.Id;
            }

            _candidateRepository.Update(candidate);
            await _candidateRepository.SaveChangesAsync();

            return Json(new { success = true });
        }

        // POST: /Candidate/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var candidate = await _candidateRepository.GetByIdAsync(id);
            if (candidate == null)
                return Json(new { success = false, message = "Candidate not found" });

            _candidateRepository.Remove(candidate);
            await _candidateRepository.SaveChangesAsync();

            return Json(new { success = true });
        }

        // GET: /Candidate/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var candidate = await _candidateRepository.GetByIdAsync(id);
            if (candidate == null)
                return NotFound();

            var election = await _electionRepository.GetByIdAsync(candidate.ElectionId);
            var totalVotes = await _electionRepository.GetTotalVotesAsync(candidate.ElectionId);

            // Map Candidate entity to CandidateDto
            var model = new CandidateDto
            {
                Id = candidate.Id,
                Name = candidate.Name,
                FirstName = candidate.Name.Split(' ').FirstOrDefault() ?? "",
                LastName = candidate.Name.Split(' ').Skip(1).FirstOrDefault() ?? "",
                Description = candidate.Description,
                PhotoUrl = candidate.PhotoUrl,
                ImageUrl = candidate.PhotoUrl,
                HighestQualification = candidate.HighestQualification,
                Qualifications = candidate.HighestQualification,
                Institution = candidate.Institution,
                GraduationYear = candidate.GraduationYear,
                CurrentPosition = candidate.CurrentPosition,
                Position = candidate.CurrentPosition,
                CurrentOrganization = candidate.CurrentOrganization,
                YearsOfExperience = candidate.YearsOfExperience,
                ProfessionalBackground = candidate.ProfessionalBackground,
                Background = candidate.ProfessionalBackground,
                PoliticalAffiliation = candidate.PoliticalAffiliation,
                PoliticalHistory = candidate.PreviousPositions,
                History = candidate.PreviousPositions,
                PreviousPositions = candidate.PreviousPositions,
                Achievements = candidate.Achievements,
                VisionStatement = candidate.VisionStatement,
                PartyName = candidate.PoliticalAffiliation,
                Party = candidate.PoliticalAffiliation,
                Manifesto = candidate.VisionStatement,
                CampaignSlogan = candidate.CampaignSlogan,
                WebsiteUrl = candidate.WebsiteUrl,
                SocialMediaLinks = candidate.SocialMediaLinks,
                Status = candidate.Status.ToString(),
                IsActive = candidate.Status == CandidateStatus.Approved,
                IsApproved = candidate.Status == CandidateStatus.Approved,
                ApprovedDate = candidate.ApprovedDate,
                ApprovedBy = candidate.ApprovedBy,
                ElectionId = candidate.ElectionId,
                ElectionName = election?.Title ?? "Unknown Election",
                VoteCount = candidate.VoteCount,
                TotalVotes = candidate.VoteCount,
                Percentage = totalVotes > 0 ? (decimal)candidate.VoteCount / totalVotes * 100 : 0,
                CreatedAt = candidate.CreatedAt,
                UpdatedAt = candidate.UpdatedAt,
                Email = "", // Not available in current Candidate entity
                PhoneNumber = "" // Not available in current Candidate entity
            };

            return View(model);
        }
    }

    public class CandidateIndexViewModel
    {
        public Election Election { get; set; } = null!;
        public IEnumerable<Candidate> Candidates { get; set; } = new List<Candidate>();
        public int TotalVotes { get; set; }
    }

    public class CandidateDetailViewModel
    {
        public Candidate Candidate { get; set; } = null!;
        public Election Election { get; set; } = null!;
        public decimal VotePercentage { get; set; }
    }
}
