using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EVote.Core.Entities;
using EVote.Core.Interfaces;
using System.Text;

namespace EVote.Web.Controllers
{
    [Authorize(Roles = "SuperAdmin,Owner,CompanyAdmin")]
    public class ReportsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IElectionRepository _electionRepository;
        private readonly ICandidateRepository _candidateRepository;
        private readonly IVoteRepository _voteRepository;
        private readonly ICompanyRepository _companyRepository;

        public ReportsController(
            UserManager<ApplicationUser> userManager,
            IElectionRepository electionRepository,
            ICandidateRepository candidateRepository,
            IVoteRepository voteRepository,
            ICompanyRepository companyRepository)
        {
            _userManager = userManager;
            _electionRepository = electionRepository;
            _candidateRepository = candidateRepository;
            _voteRepository = voteRepository;
            _companyRepository = companyRepository;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var model = new ReportsIndexViewModel();

            if (User.IsInRole("SuperAdmin"))
            {
                model.TotalElections = (await _electionRepository.GetAllAsync()).Count();
                model.ActiveElections = (await _electionRepository.GetAllAsync()).Count(e => e.IsActive);
                model.TotalCompanies = (await _companyRepository.GetAllAsync()).Count();
                model.TotalVotes = await _voteRepository.GetTotalVotesCountAsync();
            }
            else if (user.CompanyId.HasValue)
            {
                var elections = await _electionRepository.GetElectionsByCompanyAsync(user.CompanyId.Value);
                model.TotalElections = elections.Count();
                model.ActiveElections = elections.Count(e => e.IsActive);
                model.TotalCompanies = 1;
                model.TotalVotes = 0; // Would need to calculate from company elections
            }

            return View(model);
        }

        public async Task<IActionResult> ElectionSummary(int? companyId = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            IEnumerable<Election> elections;

            if (User.IsInRole("SuperAdmin") && companyId.HasValue)
            {
                elections = await _electionRepository.GetElectionsByCompanyAsync(companyId.Value);
            }
            else if (User.IsInRole("SuperAdmin"))
            {
                elections = await _electionRepository.GetAllAsync();
            }
            else if (user.CompanyId.HasValue)
            {
                elections = await _electionRepository.GetElectionsByCompanyAsync(user.CompanyId.Value);
            }
            else
            {
                return Forbid();
            }

            var reportData = new List<ElectionSummaryReportItem>();

            foreach (var election in elections)
            {
                var candidates = await _candidateRepository.GetCandidatesByElectionAsync(election.Id);
                var totalVotes = await _electionRepository.GetTotalVotesAsync(election.Id);

                reportData.Add(new ElectionSummaryReportItem
                {
                    ElectionId = election.Id,
                    ElectionTitle = election.Title,
                    StartDate = election.StartDate,
                    EndDate = election.EndDate,
                    IsActive = election.IsActive,
                    IsPublished = election.IsPublished,
                    CandidateCount = candidates.Count(),
                    TotalVotes = totalVotes,
                    Winner = candidates.OrderByDescending(c => c.VoteCount).FirstOrDefault()?.Name ?? "No votes yet"
                });
            }

            return View(reportData);
        }

        public async Task<IActionResult> VotingActivity(int electionId)
        {
            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user?.CompanyId != election.CompanyId && !User.IsInRole("SuperAdmin"))
                return Forbid();

            var votes = await _voteRepository.GetVotesByElectionAsync(electionId);
            var candidates = await _candidateRepository.GetCandidatesByElectionAsync(electionId);

            var model = new VotingActivityReportViewModel
            {
                Election = election,
                Votes = votes.ToList(),
                Candidates = candidates.ToList(),
                HourlyVotingData = GetHourlyVotingData(votes),
                DailyVotingData = GetDailyVotingData(votes)
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ExportElectionSummary(string format = "csv", int? companyId = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            IEnumerable<Election> elections;

            if (User.IsInRole("SuperAdmin") && companyId.HasValue)
            {
                elections = await _electionRepository.GetElectionsByCompanyAsync(companyId.Value);
            }
            else if (User.IsInRole("SuperAdmin"))
            {
                elections = await _electionRepository.GetAllAsync();
            }
            else if (user.CompanyId.HasValue)
            {
                elections = await _electionRepository.GetElectionsByCompanyAsync(user.CompanyId.Value);
            }
            else
            {
                return Forbid();
            }

            if (format.ToLower() == "json")
            {
                return await ExportElectionSummaryAsJson(elections);
            }
            else
            {
                return await ExportElectionSummaryAsCsv(elections);
            }
        }

        private async Task<IActionResult> ExportElectionSummaryAsCsv(IEnumerable<Election> elections)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Election ID,Title,Start Date,End Date,Status,Published,Candidates,Total Votes,Winner");

            foreach (var election in elections)
            {
                var candidates = await _candidateRepository.GetCandidatesByElectionAsync(election.Id);
                var totalVotes = await _electionRepository.GetTotalVotesAsync(election.Id);
                var winner = candidates.OrderByDescending(c => c.VoteCount).FirstOrDefault()?.Name ?? "No votes yet";

                csv.AppendLine($"{election.Id}," +
                    $"\"{election.Title}\"," +
                    $"{election.StartDate:yyyy-MM-dd HH:mm}," +
                    $"{election.EndDate:yyyy-MM-dd HH:mm}," +
                    $"{(election.IsActive ? "Active" : "Inactive")}," +
                    $"{(election.IsPublished ? "Yes" : "No")}," +
                    $"{candidates.Count()}," +
                    $"{totalVotes}," +
                    $"\"{winner}\"");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            var fileName = $"Election_Summary_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            
            return File(bytes, "text/csv", fileName);
        }

        private async Task<IActionResult> ExportElectionSummaryAsJson(IEnumerable<Election> elections)
        {
            var reportData = new List<object>();

            foreach (var election in elections)
            {
                var candidates = await _candidateRepository.GetCandidatesByElectionAsync(election.Id);
                var totalVotes = await _electionRepository.GetTotalVotesAsync(election.Id);
                var winner = candidates.OrderByDescending(c => c.VoteCount).FirstOrDefault();

                reportData.Add(new
                {
                    ElectionId = election.Id,
                    Title = election.Title,
                    StartDate = election.StartDate,
                    EndDate = election.EndDate,
                    IsActive = election.IsActive,
                    IsPublished = election.IsPublished,
                    CandidateCount = candidates.Count(),
                    TotalVotes = totalVotes,
                    Winner = winner != null ? new
                    {
                        Name = winner.Name,
                        Votes = winner.VoteCount,
                        Percentage = totalVotes > 0 ? Math.Round((double)winner.VoteCount / totalVotes * 100, 2) : 0
                    } : null
                });
            }

            var exportData = new
            {
                ReportTitle = "Election Summary Report",
                GeneratedAt = DateTime.Now,
                TotalElections = elections.Count(),
                Elections = reportData
            };

            var jsonString = System.Text.Json.JsonSerializer.Serialize(exportData, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });

            var bytes = Encoding.UTF8.GetBytes(jsonString);
            var fileName = $"Election_Summary_Report_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            
            return File(bytes, "application/json", fileName);
        }

        private Dictionary<string, int> GetHourlyVotingData(IEnumerable<Vote> votes)
        {
            return votes
                .GroupBy(v => v.VotedAt.Hour)
                .ToDictionary(g => $"{g.Key:00}:00", g => g.Count());
        }

        private Dictionary<string, int> GetDailyVotingData(IEnumerable<Vote> votes)
        {
            return votes
                .GroupBy(v => v.VotedAt.Date)
                .ToDictionary(g => g.Key.ToString("yyyy-MM-dd"), g => g.Count());
        }
    }

    public class ReportsIndexViewModel
    {
        public int TotalElections { get; set; }
        public int ActiveElections { get; set; }
        public int TotalCompanies { get; set; }
        public int TotalVotes { get; set; }
    }

    public class ElectionSummaryReportItem
    {
        public int ElectionId { get; set; }
        public string ElectionTitle { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsPublished { get; set; }
        public int CandidateCount { get; set; }
        public int TotalVotes { get; set; }
        public string Winner { get; set; } = string.Empty;
    }

    public class VotingActivityReportViewModel
    {
        public Election Election { get; set; } = null!;
        public List<Vote> Votes { get; set; } = new();
        public List<Candidate> Candidates { get; set; } = new();
        public Dictionary<string, int> HourlyVotingData { get; set; } = new();
        public Dictionary<string, int> DailyVotingData { get; set; } = new();
    }
}