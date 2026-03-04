using Microsoft.AspNetCore.Identity;
using EVote.Core.Entities;
using EVote.Core.Interfaces;
using EVote.Infrastructure.Data;
using EVote.Infrastructure.Repositories;

namespace EVote.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly EVoteDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private bool _disposed;

        public ICompanyRepository Companies { get; }
        public IElectionRepository Elections { get; }
        public ICandidateRepository Candidates { get; }
        public IVoteRepository Votes { get; }
        public IInvoiceRepository Invoices { get; }
        public IQuotationRepository Quotations { get; }
        public ICompanyFolderRepository CompanyFolders { get; }
        public UserManager<ApplicationUser> UserManager => _userManager;

        public UnitOfWork(EVoteDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
            Companies = new CompanyRepository(context);
            Elections = new ElectionRepository(context);
            Candidates = new CandidateRepository(context);
            Votes = new VoteRepository(context);
            Invoices = new InvoiceRepository(context);
            Quotations = new QuotationRepository(context);
            CompanyFolders = new CompanyFolderRepository(context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
                _disposed = true;
            }
        }
    }
}
