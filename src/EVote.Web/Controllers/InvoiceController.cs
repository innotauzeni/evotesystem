using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EVote.Application.Services;
using EVote.Application.DTOs.InvoiceDtos;

namespace EVote.Web.Controllers
{
    [Authorize(Roles = "SuperAdmin,Owner,CompanyAdmin")]
    public class InvoiceController : Controller
    {
        private readonly InvoiceService _invoiceService;
        private readonly PdfService _pdfService;
        private readonly CompanyService _companyService;
        private readonly IWebHostEnvironment _environment;

        public InvoiceController(InvoiceService invoiceService, PdfService pdfService, CompanyService companyService, IWebHostEnvironment environment)
        {
            _invoiceService = invoiceService;
            _pdfService = pdfService;
            _companyService = companyService;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var invoices = await _invoiceService.GetAllInvoicesAsync();
            return View(invoices);
        }

        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
            if (invoice == null)
            {
                return NotFound();
            }
            return View(invoice);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Companies = await GetCompaniesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateInvoiceDto createInvoiceDto)
        {
            if (ModelState.IsValid)
            {
                var invoice = await _invoiceService.CreateInvoiceAsync(createInvoiceDto);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Companies = await GetCompaniesAsync();
            return View(createInvoiceDto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
            if (invoice == null)
            {
                return NotFound();
            }
            ViewBag.Companies = await GetCompaniesAsync();
            return View(invoice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateInvoiceDto updateInvoiceDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _invoiceService.UpdateInvoiceAsync(id, updateInvoiceDto);
                if (result)
                {
                    return RedirectToAction(nameof(Index));
                }
                return NotFound();
            }
            ViewBag.Companies = await GetCompaniesAsync();
            return View(updateInvoiceDto);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
            if (invoice == null)
            {
                return NotFound();
            }
            return View(invoice);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _invoiceService.DeleteInvoiceAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Send(int id)
        {
            await _invoiceService.SendInvoiceAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Cancel(int id)
        {
            await _invoiceService.CancelInvoiceAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Overdue()
        {
            var invoices = await _invoiceService.GetOverdueInvoicesAsync();
            return View("Index", invoices);
        }

        public async Task<IActionResult> Pending()
        {
            var invoices = await _invoiceService.GetPendingPaymentsAsync();
            return View("Index", invoices);
        }

        [HttpGet]
        public IActionResult RecordPayment(int invoiceId)
        {
            var model = new CreatePaymentDto { InvoiceId = invoiceId };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordPayment(CreatePaymentDto createPaymentDto)
        {
            if (ModelState.IsValid)
            {
                var payment = await _invoiceService.RecordPaymentAsync(createPaymentDto);
                return RedirectToAction(nameof(Details), new { id = createPaymentDto.InvoiceId });
            }
            return View(createPaymentDto);
        }

        [HttpGet]
        public async Task<IActionResult> GeneratePdf(int id)
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
            if (invoice == null)
            {
                return NotFound();
            }

            var pdfBytes = await _pdfService.GenerateInvoicePdfAsync(invoice);
            var fileName = $"Invoice_{invoice.InvoiceNumber}_{DateTime.Now:yyyyMMdd}.pdf";
            
            return File(pdfBytes, "application/pdf", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> Preview(int id)
        {
            var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
            if (invoice == null)
            {
                return NotFound();
            }

            return View("PdfPreview", invoice);
        }

        private async Task<List<SelectListItem>> GetCompaniesAsync()
        {
            //List<SelectListItem> data = new List<SelectListItem>();
            var company = await _companyService.GetAllCompaniesAsync();
            IEnumerable<SelectListItem> companies = company.Select(q => new SelectListItem
            {
                Text = q.Name,
                Value = q.Id.ToString(),
            });
            return companies.ToList();
        }
    }
}
