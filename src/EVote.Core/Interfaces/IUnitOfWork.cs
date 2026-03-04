using Microsoft.AspNetCore.Identity;
using EVote.Core.Entities;

namespace EVote.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICompanyRepository Companies { get; }
        IElectionRepository Elections { get; }
        ICandidateRepository Candidates { get; }
        IVoteRepository Votes { get; }
        IInvoiceRepository Invoices { get; }
        IQuotationRepository Quotations { get; }
        ICompanyFolderRepository CompanyFolders { get; }
        UserManager<ApplicationUser> UserManager { get; }
        Task<int> CompleteAsync();
    }
}
