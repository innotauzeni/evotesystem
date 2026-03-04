using Microsoft.AspNetCore.Mvc;
using EVote.Application.DTOs.ElectionDtos;
using EVote.Application.Services;

namespace EVote.Web.Controllers
{
    public class ElectionsController : Controller
    {
        private readonly ElectionService _electionService;
        private readonly CandidateService _candidateService;

        public ElectionsController(ElectionService electionService, CandidateService candidateService)
        {
            _electionService = electionService;
            _candidateService = candidateService;
        }

        // GET: Elections
        public async Task<IActionResult> Index()
        {
            var elections = await _electionService.GetAllElectionsAsync();
            return View(elections);
        }

        // GET: Elections/Details/5
        public async Task<IActionResult> Details(int id)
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

        // GET: Elections/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Elections/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateElectionDto createElectionDto)
        {
            if (ModelState.IsValid)
            {
                var election = await _electionService.CreateElectionAsync(createElectionDto);
                return RedirectToAction(nameof(Index));
            }
            return View(createElectionDto);
        }

        // GET: Elections/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var election = await _electionService.GetElectionByIdAsync(id);
            if (election == null)
            {
                return NotFound();
            }
            return View(election);
        }

        // POST: Elections/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateElectionDto updateElectionDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _electionService.UpdateElectionAsync(id, updateElectionDto);
                if (!result)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(updateElectionDto);
        }

        // GET: Elections/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var election = await _electionService.GetElectionByIdAsync(id);
            if (election == null)
            {
                return NotFound();
            }
            return View(election);
        }

        // POST: Elections/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _electionService.DeleteElectionAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Elections/Publish/5
        public async Task<IActionResult> Publish(int id)
        {
            var result = await _electionService.PublishElectionAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Elections/Close/5
        public async Task<IActionResult> Close(int id)
        {
            var result = await _electionService.CloseElectionAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Elections/Results/5
        public async Task<IActionResult> Results(int id)
        {
            var election = await _electionService.GetElectionByIdAsync(id);
            if (election == null)
            {
                return NotFound();
            }
            var candidates = await _candidateService.GetCandidatesByElectionAsync(id);
            ViewBag.Candidates = candidates;
            return View(election);
        }
    }
}
