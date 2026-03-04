using EVote.Core.Entities;
using EVote.Core.Interfaces;
using EVote.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EVote.Infrastructure.Repositories
{
    public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
    {
        public InvoiceRepository(EVoteDbContext context) : base(context)
        {
        }

        public async Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber)
        {
            return await _context.Invoices
                .Include(i => i.Items)
                .Include(i => i.Payments)
                .FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber);
        }

        public async Task<IEnumerable<Invoice>> GetByCompanyIdAsync(int companyId)
        {
            return await _context.Invoices
                .Include(i => i.Items)
                .Include(i => i.Payments)
                .Where(i => i.CompanyId == companyId)
                .OrderByDescending(i => i.IssueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Invoice>> GetByStatusAsync(InvoiceStatus status)
        {
            return await _context.Invoices
                .Include(i => i.Items)
                .Include(i => i.Company)
                .Where(i => i.Status == status)
                .OrderByDescending(i => i.IssueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Invoice>> GetOverdueInvoicesAsync()
        {
            return await _context.Invoices
                .Include(i => i.Items)
                .Include(i => i.Company)
                .Where(i => i.Status != InvoiceStatus.Paid && 
                           i.Status != InvoiceStatus.Cancelled && 
                           i.Status != InvoiceStatus.Refunded &&
                           i.DueDate < DateTime.UtcNow)
                .OrderBy(i => i.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Invoice>> GetPendingPaymentsAsync()
        {
            return await _context.Invoices
                .Include(i => i.Items)
                .Include(i => i.Payments)
                .Include(i => i.Company)
                .Where(i => i.Status == InvoiceStatus.Sent || 
                           i.Status == InvoiceStatus.Viewed ||
                           i.Status == InvoiceStatus.PartialPayment ||
                           i.Status == InvoiceStatus.Overdue)
                .OrderBy(i => i.DueDate)
                .ToListAsync();
        }
    }
}
