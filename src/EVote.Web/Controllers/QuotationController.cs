using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EVote.Application.Services;
using EVote.Application.DTOs.InvoiceDtos;
using EVote.Application.DTOs.QuotationDtos;

namespace EVote.Web.Controllers
{
    [Authorize(Roles = "SuperAdmin,Owner,CompanyAdmin")]
    public class QuotationController : Controller
    {
        private readonly QuotationService _quotationService;
        private readonly InvoiceService _invoiceService;
        private readonly PdfService _pdfService;

        public QuotationController(QuotationService quotationService, InvoiceService invoiceService, PdfService pdfService)
        {
            _quotationService = quotationService;
            _invoiceService = invoiceService;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index()
        {
            var quotations = await _quotationService.GetAllQuotationsAsync();
            return View(quotations);
        }

        public async Task<IActionResult> Details(int id)
        {
            var quotation = await _quotationService.GetQuotationByIdAsync(id);
            if (quotation == null)
            {
                return NotFound();
            }
            return View(quotation);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Companies = await GetCompaniesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateQuotationDto createQuotationDto)
        {
            if (ModelState.IsValid)
            {
                var quotation = await _quotationService.CreateQuotationAsync(createQuotationDto);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Companies = await GetCompaniesAsync();
            return View(createQuotationDto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var quotation = await _quotationService.GetQuotationByIdAsync(id);
            if (quotation == null)
            {
                return NotFound();
            }
            ViewBag.Companies = await GetCompaniesAsync();
            return View(quotation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateQuotationDto updateQuotationDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _quotationService.UpdateQuotationAsync(id, updateQuotationDto);
                if (result)
                {
                    return RedirectToAction(nameof(Index));
                }
                return NotFound();
            }
            ViewBag.Companies = await GetCompaniesAsync();
            return View(updateQuotationDto);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var quotation = await _quotationService.GetQuotationByIdAsync(id);
            if (quotation == null)
            {
                return NotFound();
            }
            return View(quotation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _quotationService.DeleteQuotationAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Send(int id)
        {
            await _quotationService.SendQuotationAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Approve(int id)
        {
            await _quotationService.ApproveQuotationAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Reject(int id)
        {
            await _quotationService.RejectQuotationAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ConvertToInvoice(int id)
        {
            var invoice = await _quotationService.ConvertToInvoiceAsync(id);
            return RedirectToAction("Details", "Invoice", new { id = invoice.Id });
        }

        public async Task<IActionResult> PendingApprovals()
        {
            var quotations = await _quotationService.GetPendingApprovalsAsync();
            return View("Index", quotations);
        }

        [HttpGet]
        public async Task<IActionResult> GeneratePdf(int id)
        {
            var quotation = await _quotationService.GetQuotationByIdAsync(id);
            if (quotation == null)
            {
                return NotFound();
            }

            var pdfBytes = await _pdfService.GenerateQuotationPdfAsync(quotation);
            var fileName = $"Quotation_{quotation.QuotationNumber}_{DateTime.Now:yyyyMMdd}.pdf";
            
            return File(pdfBytes, "application/pdf", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> Preview(int id)
        {
            var quotation = await _quotationService.GetQuotationByIdAsync(id);
            if (quotation == null)
            {
                return NotFound();
            }

            return View("PdfPreview", quotation);
        }

        private async Task<List<SelectListItem>> GetCompaniesAsync()
        {
            // This would normally come from a company service
            return new List<SelectListItem>();
        }
    }
}
