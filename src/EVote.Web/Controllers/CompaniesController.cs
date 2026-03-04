using Microsoft.AspNetCore.Mvc;
using EVote.Application.DTOs.CompanyDtos;
using EVote.Application.Services;
using EVote.Core.Interfaces;

namespace EVote.Web.Controllers
{
    public class CompaniesController : Controller
    {
        private readonly CompanyService _companyService;
        private readonly ICompanyRepository _companyRepository;
        private readonly IWebHostEnvironment _environment;

        public CompaniesController(CompanyService companyService, ICompanyRepository companyRepository, IWebHostEnvironment environment)
        {
            _companyService = companyService;
            _companyRepository = companyRepository;
            _environment = environment;
        }

        // GET: Companies
        public async Task<IActionResult> Index()
        {
            var companies = await _companyService.GetAllCompaniesAsync();
            return View(companies);
        }

        // GET: Companies/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var company = await _companyService.GetCompanyByIdAsync(id);
            if (company == null)
            {
                return NotFound();
            }
            return View(company);
        }

        // GET: Companies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Companies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCompanyDto createCompanyDto)
        {
            if (ModelState.IsValid)
            {
                var company = await _companyService.CreateCompanyAsync(createCompanyDto);
                return RedirectToAction(nameof(Index));
            }
            return View(createCompanyDto);
        }

        // GET: Companies/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var company = await _companyService.GetCompanyByIdAsync(id);
            if (company == null)
            {
                return NotFound();
            }
            return View(company);
        }

        // POST: Companies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateCompanyDto updateCompanyDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _companyService.UpdateCompanyAsync(id, updateCompanyDto);
                if (!result)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(updateCompanyDto);
        }

        // GET: Companies/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var company = await _companyService.GetCompanyByIdAsync(id);
            if (company == null)
            {
                return NotFound();
            }
            return View(company);
        }

        // POST: Companies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _companyService.DeleteCompanyAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Companies/UploadLogo/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadLogo(int id, IFormFile logo)
        {
            if (logo == null || logo.Length == 0)
            {
                ModelState.AddModelError("", "Please select a file to upload.");
                return RedirectToAction("Edit", new { id });
            }

            // Validate file type
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
            if (!allowedTypes.Contains(logo.ContentType))
            {
                ModelState.AddModelError("", "Only image files (JPEG, PNG, GIF, WebP) are allowed.");
                return RedirectToAction("Edit", new { id });
            }

            // Convert IFormFile to byte array
            byte[] logoBytes;
            using (var memoryStream = new MemoryStream())
            {
                await logo.CopyToAsync(memoryStream);
                logoBytes = memoryStream.ToArray();
            }

            var result = await _companyService.UploadLogoAsync(id, logoBytes, logo.FileName);
            if (!result)
            {
                ModelState.AddModelError("", "Failed to upload logo. Company not found.");
                return RedirectToAction("Edit", new { id });
            }

            return RedirectToAction("Edit", new { id });
        }
    }
}
