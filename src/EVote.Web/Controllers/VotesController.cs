using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EVote.Application.DTOs.VoteDtos;
using EVote.Application.Services;
using EVote.Core.Entities;
using Microsoft.AspNetCore.Identity;

namespace EVote.Web.Controllers
{
    [Authorize]
    public class VotesController : Controller
    {
        private readonly VoteService _voteService;
        private readonly ElectionService _electionService;
        private readonly CandidateService _candidateService;
        private readonly UserManager<ApplicationUser> _userManager;

        public VotesController(
            VoteService voteService,
            ElectionService electionService,
            CandidateService candidateService,
            UserManager<ApplicationUser> userManager)
        {
            _voteService = voteService;
            _electionService = electionService;
            _candidateService = candidateService;
            _userManager = userManager;
        }

        // GET: Votes
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var elections = await _electionService.GetPublishedElectionsByCompanyAsync(user.CompanyId ?? 0);
            return View(elections);
        }

        // GET: Votes/Cast/5
        public async Task<IActionResult> Cast(int id)
        {
            var election = await _electionService.GetElectionWithCandidatesAsync(id);
            if (election == null)
            {
                return NotFound();
            }

            var candidates = await _candidateService.GetCandidatesByElectionAsync(id);
            ViewBag.Candidates = candidates;
            return View(election);
        }

        // POST: Votes/Cast/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cast(int id, int candidateId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var createVoteDto = new CreateVoteDto
                {
                    ElectionId = id,
                    CandidateId = candidateId,
                    UserId = user.Id,
                    IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };

                await _voteService.CastVoteAsync(createVoteDto);
                TempData["Success"] = "Your vote has been cast successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Cast), new { id });
            }
        }

        // GET: Votes/Results/5
        public async Task<IActionResult> Results(int id)
        {
            var election = await _electionService.GetElectionByIdAsync(id);
            if (election == null)
            {
                return NotFound();
            }

            var candidates = await _voteService.GetElectionResultsAsync(id);
            var winner = await _voteService.GetWinnerAsync(id);
            var totalVotes = await _voteService.GetTotalVotesAsync(id);

            ViewBag.Candidates = candidates;
            ViewBag.Winner = winner;
            ViewBag.TotalVotes = totalVotes;

            return View(election);
        }

        // GET: Votes/HasVoted/5
        public async Task<IActionResult> HasVoted(int electionId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { hasVoted = false });
            }

            var hasVoted = await _voteService.HasUserVotedAsync(electionId, user.Id);
            return Json(new { hasVoted });
        }
    }
}
