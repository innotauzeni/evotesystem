using EVote.Core.Entities;

namespace EVote.Core.Interfaces
{
    public interface IQuotationRepository : IRepository<Quotation>
    {
        Task<Quotation?> GetByQuotationNumberAsync(string quotationNumber);
        Task<IEnumerable<Quotation>> GetByCompanyIdAsync(int companyId);
        Task<IEnumerable<Quotation>> GetByStatusAsync(QuotationStatus status);
        Task<IEnumerable<Quotation>> GetPendingApprovalsAsync();
        Task<Quotation?> GetWithItemsAsync(int id);
    }
}
