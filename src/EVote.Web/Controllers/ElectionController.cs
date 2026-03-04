using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EVote.Core.Entities;
using EVote.Application.DTOs.ElectionDtos;
using EVote.Core.Interfaces;

namespace EVote.Web.Controllers
{
    [Authorize]
    public class ElectionController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IElectionRepository _electionRepository;
        private readonly ICandidateRepository _candidateRepository;
        private readonly ILogger<ElectionController> _logger;

        public ElectionController(
            UserManager<ApplicationUser> userManager,
            IElectionRepository electionRepository,
            ICandidateRepository candidateRepository,
            ILogger<ElectionController> logger)
        {
            _userManager = userManager;
            _electionRepository = electionRepository;
            _candidateRepository = candidateRepository;
            _logger = logger;
        }

        // GET: /Election/Index
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            IEnumerable<Election> elections;
            
            if (User.IsInRole("SuperAdmin"))
            {
                elections = await _electionRepository.GetAllAsync();
            }
            else if (user.CompanyId.HasValue)
            {
                elections = await _electionRepository.GetElectionsByCompanyAsync(user.CompanyId.Value);
            }
            else
            {
                return RedirectToAction("Register", "Company");
            }

            return View(elections);
        }

        // GET: /Election/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var election = await _electionRepository.GetElectionWithCandidatesAsync(id);
            if (election == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user?.CompanyId != election.CompanyId && !User.IsInRole("SuperAdmin"))
                return Forbid();

            var totalVotes = await _electionRepository.GetTotalVotesAsync(id);
            
            var model = new ElectionDetailViewModel
            {
                Election = election,
                Candidates = election.Candidates.ToList(),
                TotalVotes = totalVotes
            };

            return View(model);
        }

        // GET: /Election/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            if (!user.CompanyId.HasValue && !User.IsInRole("SuperAdmin"))
                return RedirectToAction("Register", "Company");

            var model = new CreateElectionDto
            {
                CompanyId = user.CompanyId ?? 0,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(7)
            };

            return View(model);
        }

        // POST: /Election/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateElectionDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var election = new Election
            {
                Title = model.Title,
                Description = model.Description,
                CompanyId = model.CompanyId,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                IsActive = true,
                IsPublished = false,
                AllowMultipleVotes = model.AllowMultipleVotes,
                ShowRealTimeResults = model.ShowRealTimeResults
            };

            await _electionRepository.AddAsync(election);
            await _electionRepository.SaveChangesAsync();

            _logger.LogInformation("New election {ElectionTitle} created at {Time}", election.Title, DateTime.UtcNow);

            TempData["SuccessMessage"] = "Election created successfully!";
            return RedirectToAction("Details", new { id = election.Id });
        }

        // GET: /Election/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var election = await _electionRepository.GetByIdAsync(id);
            if (election == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user?.CompanyId != election.CompanyId && !User.IsInRole("SuperAdmin"))
                return Forbid();

            var model = new ElectionDto
            {
                Id = election.Id,
                Title = election.Title,
                Description = election.Description,
                CompanyId = election.CompanyId,
                StartDate = election.StartDate,
                EndDate = election.EndDate,
                IsActive = election.IsActive,
                IsPublished = election.IsPublished,
                AllowMultipleVotes = election.AllowMultipleVotes,
                ShowRealTimeResults = election.ShowRealTimeResults
            };

            return View(model);
        }

        // POST: /Election/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ElectionDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var election = await _electionRepository.GetByIdAsync(model.Id);
            if (election == null)
                return NotFound();

            election.Title = model.Title;
            election.Description = model.Description;
            election.StartDate = model.StartDate;
            election.EndDate = model.EndDate;
            election.IsActive = model.IsActive;
            election.IsPublished = model.IsPublished;
            election.AllowMultipleVotes = model.AllowMultipleVotes;
            election.ShowRealTimeResults = model.ShowRealTimeResults;

            _electionRepository.Update(election);
            await _electionRepository.SaveChangesAsync();

            TempData["SuccessMessage"] = "Election updated successfully!";
            return RedirectToAction("Index");
        }

        // POST: /Election/Publish/5
        [HttpPost]
        public async Task<IActionResult> Publish(int id, bool publish)
        {
            var election = await _electionRepository.GetByIdAsync(id);
            if (election == null)
                return Json(new { success = false, message = "Election not found" });

            var user = await _userManager.GetUserAsync(User);
            if (user?.CompanyId != election.CompanyId && !User.IsInRole("SuperAdmin"))
                return Json(new { success = false, message = "Unauthorized" });

            election.IsPublished = publish;
            _electionRepository.Update(election);
            await _electionRepository.SaveChangesAsync();

            var message = publish ? "Election published successfully" : "Election unpublished successfully";
            _logger.LogInformation("{Message}: {ElectionTitle} (ID: {ElectionId})", message, election.Title, election.Id);

            return Json(new { success = true, isPublished = publish, message });
        }

        // POST: /Election/Start/5
        [HttpPost]
        public async Task<IActionResult> Start(int id)
        {
            var election = await _electionRepository.GetByIdAsync(id);
            if (election == null)
                return Json(new { success = false, message = "Election not found" });

            var user = await _userManager.GetUserAsync(User);
            if (user?.CompanyId != election.CompanyId && !User.IsInRole("SuperAdmin"))
                return Json(new { success = false, message = "Unauthorized" });

            if (!election.IsPublished)
                return Json(new { success = false, message = "Election must be published before starting" });

            if (election.StartDate > DateTime.UtcNow)
                return Json(new { success = false, message = "Election start date has not been reached" });

            if (election.EndDate <= DateTime.UtcNow)
                return Json(new { success = false, message = "Election end date has passed" });

            election.IsActive = true;
            _electionRepository.Update(election);
            await _electionRepository.SaveChangesAsync();

            _logger.LogInformation("Election started manually: {ElectionTitle} (ID: {ElectionId})", election.Title, election.Id);

            return Json(new { success = true, message = "Election started successfully" });
        }

        // POST: /Election/Stop/5
        [HttpPost]
        public async Task<IActionResult> Stop(int id)
        {
            var election = await _electionRepository.GetByIdAsync(id);
            if (election == null)
                return Json(new { success = false, message = "Election not found" });

            var user = await _userManager.GetUserAsync(User);
            if (user?.CompanyId != election.CompanyId && !User.IsInRole("SuperAdmin"))
                return Json(new { success = false, message = "Unauthorized" });

            if (!election.IsActive)
                return Json(new { success = false, message = "Election is not currently active" });

            election.IsActive = false;
            _electionRepository.Update(election);
            await _electionRepository.SaveChangesAsync();

            _logger.LogInformation("Election stopped manually: {ElectionTitle} (ID: {ElectionId})", election.Title, election.Id);

            return Json(new { success = true, message = "Election stopped successfully" });
        }

        // POST: /Election/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var election = await _electionRepository.GetByIdAsync(id);
            if (election == null)
                return Json(new { success = false, message = "Election not found" });

            _electionRepository.Remove(election);
            await _electionRepository.SaveChangesAsync();

            return Json(new { success = true });
        }

        // GET: /Election/Results/5
        public async Task<IActionResult> Results(int id)
        {
            var election = await _electionRepository.GetElectionWithResultsAsync(id);
            if (election == null)
                return NotFound();

            var totalVotes = await _electionRepository.GetTotalVotesAsync(id);
            var candidates = election.Candidates.OrderByDescending(c => c.VoteCount).ToList();

            var model = new ElectionResultsViewModel
            {
                Election = election,
                Candidates = candidates,
                TotalVotes = totalVotes,
                Winner = candidates.FirstOrDefault()
            };

            return View(model);
        }

        // GET: /Election/Manage/5
        [HttpGet]
        public async Task<IActionResult> Manage(int id)
        {
            var election = await _electionRepository.GetElectionWithCandidatesAsync(id);
            if (election == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user?.CompanyId != election.CompanyId && !User.IsInRole("SuperAdmin"))
                return Forbid();

            var model = new ElectionManageViewModel
            {
                Election = election,
                Candidates = election.Candidates.ToList(),
                TotalVoters = 0, // Would need to count company users
                VotedUsers = 0 // Would need to track who voted
            };

            return View(model);
        }

        // GET: /Election/ExportResults/5
        [HttpGet]
        public async Task<IActionResult> ExportResults(int id, string format = "csv")
        {
            var election = await _electionRepository.GetElectionWithResultsAsync(id);
            if (election == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user?.CompanyId != election.CompanyId && !User.IsInRole("SuperAdmin"))
                return Forbid();

            var totalVotes = await _electionRepository.GetTotalVotesAsync(id);
            var candidates = election.Candidates.OrderByDescending(c => c.VoteCount).ToList();

            if (format.ToLower() == "json")
            {
                return await ExportResultsAsJson(election, candidates, totalVotes);
            }
            else
            {
                return await ExportResultsAsCsv(election, candidates, totalVotes);
            }
        }

        private async Task<IActionResult> ExportResultsAsCsv(Election election, List<Candidate> candidates, int totalVotes)
        {
            // Generate CSV content
            var csvContent = new System.Text.StringBuilder();
            
            // Add header
            csvContent.AppendLine("Election Results Export");
            csvContent.AppendLine($"Election: {election.Title}");
            csvContent.AppendLine($"Description: {election.Description ?? "N/A"}");
            csvContent.AppendLine($"Start Date: {election.StartDate:yyyy-MM-dd HH:mm}");
            csvContent.AppendLine($"End Date: {election.EndDate:yyyy-MM-dd HH:mm}");
            csvContent.AppendLine($"Total Votes Cast: {totalVotes}");
            csvContent.AppendLine($"Export Date: {DateTime.Now:yyyy-MM-dd HH:mm}");
            csvContent.AppendLine();
            
            // Add results table header
            csvContent.AppendLine("Rank,Candidate Name,Current Position,Political Affiliation,Votes,Percentage,Status");
            
            // Add candidate results
            int rank = 1;
            foreach (var candidate in candidates)
            {
                var percentage = totalVotes > 0 ? Math.Round((double)candidate.VoteCount / totalVotes * 100, 2) : 0;
                csvContent.AppendLine($"{rank}," +
                    $"\"{candidate.Name}\"," +
                    $"\"{candidate.CurrentPosition ?? "N/A"}\"," +
                    $"\"{candidate.PoliticalAffiliation ?? "N/A"}\"," +
                    $"{candidate.VoteCount}," +
                    $"{percentage}%," +
                    $"{candidate.Status}");
                rank++;
            }
            
            // Add summary
            csvContent.AppendLine();
            csvContent.AppendLine("Summary:");
            if (candidates.Any() && totalVotes > 0)
            {
                var winner = candidates.First();
                csvContent.AppendLine($"Winner: {winner.Name} with {winner.VoteCount} votes ({Math.Round((double)winner.VoteCount / totalVotes * 100, 2)}%)");
            }
            else
            {
                csvContent.AppendLine("No votes cast yet");
            }
            
            csvContent.AppendLine($"Total Candidates: {candidates.Count}");
            csvContent.AppendLine($"Total Votes: {totalVotes}");

            var bytes = System.Text.Encoding.UTF8.GetBytes(csvContent.ToString());
            var fileName = $"Election_Results_{election.Title.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            
            return File(bytes, "text/csv", fileName);
        }

        private async Task<IActionResult> ExportResultsAsJson(Election election, List<Candidate> candidates, int totalVotes)
        {
            var exportData = new
            {
                Election = new
                {
                    Id = election.Id,
                    Title = election.Title,
                    Description = election.Description,
                    StartDate = election.StartDate,
                    EndDate = election.EndDate,
                    IsActive = election.IsActive,
                    IsPublished = election.IsPublished
                },
                Results = new
                {
                    TotalVotes = totalVotes,
                    TotalCandidates = candidates.Count,
                    ExportDate = DateTime.Now,
                    Winner = candidates.FirstOrDefault() != null ? new
                    {
                        Name = candidates.First().Name,
                        Votes = candidates.First().VoteCount,
                        Percentage = totalVotes > 0 ? Math.Round((double)candidates.First().VoteCount / totalVotes * 100, 2) : 0
                    } : null,
                    Candidates = candidates.Select((candidate, index) => new
                    {
                        Rank = index + 1,
                        Id = candidate.Id,
                        Name = candidate.Name,
                        CurrentPosition = candidate.CurrentPosition,
                        PoliticalAffiliation = candidate.PoliticalAffiliation,
                        Votes = candidate.VoteCount,
                        Percentage = totalVotes > 0 ? Math.Round((double)candidate.VoteCount / totalVotes * 100, 2) : 0,
                        Status = candidate.Status.ToString()
                    }).ToList()
                }
            };

            var jsonString = System.Text.Json.JsonSerializer.Serialize(exportData, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });

            var bytes = System.Text.Encoding.UTF8.GetBytes(jsonString);
            var fileName = $"Election_Results_{election.Title.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            
            return File(bytes, "application/json", fileName);
        }
    }

    public class ElectionDetailViewModel
    {
        public Election Election { get; set; } = null!;
        public List<Candidate> Candidates { get; set; } = new();
        public int TotalVotes { get; set; }
    }

    public class ElectionResultsViewModel
    {
        public Election Election { get; set; } = null!;
        public List<Candidate> Candidates { get; set; } = new();
        public int TotalVotes { get; set; }
        public Candidate? Winner { get; set; }
    }

    public class ElectionManageViewModel
    {
        public Election Election { get; set; } = null!;
        public List<Candidate> Candidates { get; set; } = new();
        public int TotalVoters { get; set; }
        public int VotedUsers { get; set; }
    }
}
