using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EVote.Core.Entities;
using EVote.Application.DTOs.VoteDtos;
using EVote.Core.Interfaces;
using EVote.Web.Models;

namespace EVote.Web.Controllers
{
    [Authorize]
    public class VoteController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IVoteRepository _voteRepository;
        private readonly ICandidateRepository _candidateRepository;
        private readonly IElectionRepository _electionRepository;
        private readonly ILogger<VoteController> _logger;

        public VoteController(
            UserManager<ApplicationUser> userManager,
            IVoteRepository voteRepository,
            ICandidateRepository candidateRepository,
            IElectionRepository electionRepository,
            ILogger<VoteController> logger)
        {
            _userManager = userManager;
            _voteRepository = voteRepository;
            _candidateRepository = candidateRepository;
            _electionRepository = electionRepository;
            _logger = logger;
        }

        // GET: /Vote/Cast/5
        public async Task<IActionResult> Cast(int electionId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            // Check verification status
            if (user.VerificationStatus != VerificationStatus.Verified)
            {
                TempData["ErrorMessage"] = "Your account is not verified. Please contact your organization administrator.";
                return RedirectToAction("Index", "Home");
            }

            var election = await _electionRepository.GetElectionWithCandidatesAsync(electionId);
            if (election == null)
                return NotFound();

            // Check if election is active and published
            if (!election.IsPublished || !election.IsActive)
            {
                TempData["ErrorMessage"] = "This election is not available for voting.";
                return RedirectToAction("Index", "Home");
            }

            // Check if election has started
            if (DateTime.UtcNow < election.StartDate)
            {
                TempData["ErrorMessage"] = "This election has not started yet.";
                return RedirectToAction("Index", "Home");
            }

            // Check if election has ended
            if (DateTime.UtcNow > election.EndDate)
            {
                TempData["ErrorMessage"] = "This election has ended.";
                return RedirectToAction("Index", "Home");
            }

            // Check if user has already voted (if not allowing multiple votes)
            if (!election.AllowMultipleVotes)
            {
                var existingVote = await _voteRepository.GetVoteByUserAndElectionAsync(user.Id, electionId);
                if (existingVote != null)
                {
                    TempData["ErrorMessage"] = "You have already cast your vote in this election.";
                    return RedirectToAction("Election", "Home", new { id = electionId });
                }
            }

            var model = new CastVoteViewModel
            {
                Election = election,
                Candidates = election.Candidates.Where(c => c.Status == CandidateStatus.Approved).ToList(),
                UserId = user.Id
            };

            return View("CastVote", model);
        }

        // POST: /Vote/Cast
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cast(CreateVoteDto model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            if (user.VerificationStatus != VerificationStatus.Verified)
            {
                return Json(new { success = false, message = "Your account is not verified." });
            }

            var election = await _electionRepository.GetByIdAsync(model.ElectionId);
            if (election == null)
                return Json(new { success = false, message = "Election not found" });

            if (!election.IsPublished || !election.IsActive)
                return Json(new { success = false, message = "Election is not available" });

            if (DateTime.UtcNow < election.StartDate || DateTime.UtcNow > election.EndDate)
                return Json(new { success = false, message = "Election is not active" });

            var candidate = await _candidateRepository.GetByIdAsync(model.CandidateId);
            if (candidate == null || candidate.ElectionId != model.ElectionId)
                return Json(new { success = false, message = "Invalid candidate" });

            if (!election.AllowMultipleVotes)
            {
                var existingVote = await _voteRepository.GetVoteByUserAndElectionAsync(user.Id, model.ElectionId);
                if (existingVote != null)
                    return Json(new { success = false, message = "You have already voted" });
            }

            var vote = new Vote
            {
                ElectionId = model.ElectionId,
                CandidateId = model.CandidateId,
                UserId = user.Id
            };

            await _voteRepository.AddAsync(vote);
            
            // Update candidate vote count
            candidate.VoteCount++;
            _candidateRepository.Update(candidate);
            
            await _voteRepository.SaveChangesAsync();

            _logger.LogInformation("User {UserId} voted for candidate {CandidateId} in election {ElectionId}", 
                user.Id, model.CandidateId, model.ElectionId);

            return Json(new { success = true, message = "Vote cast successfully!" });
        }

        // GET: /Vote/MyVotes
        public async Task<IActionResult> MyVotes()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var votes = await _voteRepository.GetVotesByUserAsync(user.Id);
            var voteDtos = new List<VoteDto>();

            foreach (var vote in votes)
            {
                var election = await _electionRepository.GetByIdAsync(vote.ElectionId);
                var candidate = await _candidateRepository.GetByIdAsync(vote.CandidateId);
                
                voteDtos.Add(new VoteDto
                {
                    Id = vote.Id,
                    ElectionId = vote.ElectionId,
                    ElectionTitle = election?.Title ?? "",
                    CandidateId = vote.CandidateId,
                    CandidateName = candidate?.Name ?? "",
                    VotedAt = vote.CreatedAt
                });
            }

            return View(voteDtos);
        }

        // GET: /Vote/Confirmation/5
        public async Task<IActionResult> Confirmation(int electionId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var election = await _electionRepository.GetByIdAsync(electionId);
            if (election == null)
                return NotFound();

            var vote = await _voteRepository.GetVoteByUserAndElectionAsync(user.Id, electionId);
            if (vote == null)
                return RedirectToAction("Cast", new { electionId });

            var candidate = await _candidateRepository.GetByIdAsync(vote.CandidateId);

            var model = new VoteConfirmationViewModel
            {
                Election = election,
                Candidate = candidate!,
                VotedAt = vote.CreatedAt
            };

            return View(model);
        }
    }
}
