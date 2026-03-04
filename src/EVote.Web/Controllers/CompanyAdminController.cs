using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVote.Core.Entities;
using EVote.Web.Models;
using EVote.Application.DTOs.CompanyDtos;
using EVote.Application.Services;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace EVote.Web.Controllers
{
    [Authorize(Roles = "CompanyAdmin")]
    public class CompanyAdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly CompanyService _companyService;
        private readonly ElectionService _electionService;
        private readonly CandidateService _candidateService;
        private readonly IMapper _mapper;

        public CompanyAdminController(
            UserManager<ApplicationUser> userManager,
            CompanyService companyService,
            ElectionService electionService,
            CandidateService candidateService,
            IMapper mapper)
        {
            _userManager = userManager;
            _companyService = companyService;
            _electionService = electionService;
            _candidateService = candidateService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.CompanyId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var company = await _companyService.GetCompanyByIdAsync(user.CompanyId.Value);
            if (company == null)
            {
                return NotFound("Company not found");
            }

            var elections = await _electionService.GetElectionsByCompanyAsync(user.CompanyId.Value);
            var totalCandidates = await _candidateService.CountByCompanyAsync(user.CompanyId.Value);
            
            // For now, use placeholder values for verified voters and pending verifications
            // These would need to be implemented with additional service methods
            ViewBag.TotalVoters = company.EmployeeCount ?? 0;
            ViewBag.VerifiedVoters = 0; // TODO: Implement
            ViewBag.ActiveElections = elections.Count(e => e.IsActive && e.IsPublished);
            ViewBag.TotalCandidates = totalCandidates;
            ViewBag.PendingVerifications = 0; // TODO: Implement
            
            // Pass recent elections (limit to 5)
            ViewBag.RecentElections = elections
                .OrderByDescending(e => e.StartDate)
                .Take(5)
                .Select(e => new 
                {
                    Id = e.Id,
                    Title = e.Title,
                    Status = e.IsActive ? "Active" : (e.StartDate > DateTime.UtcNow ? "Pending" : "Ended"),
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    CandidateCount = 0 // TODO: Implement
                })
                .ToList();

            return View();
        }
    }
}
