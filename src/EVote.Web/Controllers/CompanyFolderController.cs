using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVote.Core.Interfaces;

namespace EVote.Web.Controllers
{
    [Authorize(Roles = "SuperAdmin,Owner")]
    public class CompanyFolderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;

        public CompanyFolderController(IUnitOfWork unitOfWork, IWebHostEnvironment environment)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var folders = await _unitOfWork.CompanyFolders.GetAllAsync();
            return View(folders);
        }

        public async Task<IActionResult> Details(int id)
        {
            var folder = await _unitOfWork.CompanyFolders.GetByIdAsync(id);
            if (folder == null)
                return NotFound();

            return View(folder);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name, int companyId, string folderType)
        {
            // Create folder logic
            var folderPath = Path.Combine(_environment.WebRootPath, "Companies", companyId.ToString(), name);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Browse(int companyId)
        {
            var company = await _unitOfWork.Companies.GetByIdAsync(companyId);
            if (company == null)
                return NotFound();

            var folders = await _unitOfWork.CompanyFolders.GetByCompanyIdAsync(companyId);
            ViewBag.Company = company;
            return View(folders);
        }
    }
}
