using EVote.Core.Entities;
using EVote.Core.Interfaces;
using EVote.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EVote.Infrastructure.Repositories
{
    public class QuotationRepository : Repository<Quotation>, IQuotationRepository
    {
        public QuotationRepository(EVoteDbContext context) : base(context)
        {
        }

        public async Task<Quotation?> GetByQuotationNumberAsync(string quotationNumber)
        {
            return await _context.Quotations
                .Include(q => q.Items)
                .FirstOrDefaultAsync(q => q.QuotationNumber == quotationNumber);
        }

        public async Task<IEnumerable<Quotation>> GetByCompanyIdAsync(int companyId)
        {
            return await _context.Quotations
                .Include(q => q.Items)
                .Where(q => q.CompanyId == companyId)
                .OrderByDescending(q => q.IssueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Quotation>> GetByStatusAsync(QuotationStatus status)
        {
            return await _context.Quotations
                .Include(q => q.Items)
                .Include(q => q.Company)
                .Where(q => q.Status == status)
                .OrderByDescending(q => q.IssueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Quotation>> GetPendingApprovalsAsync()
        {
            return await _context.Quotations
                .Include(q => q.Items)
                .Include(q => q.Company)
                .Where(q => q.Status == QuotationStatus.Sent || 
                           q.Status == QuotationStatus.Viewed)
                .OrderBy(q => q.ValidUntil)
                .ToListAsync();
        }

        public async Task<Quotation?> GetWithItemsAsync(int id)
        {
            return await _context.Quotations
                .Include(q => q.Items)
                .FirstOrDefaultAsync(q => q.Id == id);
        }
    }
}
