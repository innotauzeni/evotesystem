using EVote.Core.Entities;
using EVote.Core.Interfaces;
using EVote.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EVote.Infrastructure.Repositories
{
    public class ElectionRepository : Repository<Election>, IElectionRepository
    {
        public ElectionRepository(EVoteDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Election>> GetActiveElectionsByCompanyAsync(int companyId)
        {
            return await _context.Elections
                .Where(e => e.CompanyId == companyId && e.IsActive && !e.IsDeleted)
                .OrderByDescending(e => e.StartDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Election>> GetPublishedElectionsByCompanyAsync(int companyId)
        {
            return await _context.Elections
                .Where(e => e.CompanyId == companyId && e.IsPublished && e.IsActive && !e.IsDeleted)
                .OrderByDescending(e => e.StartDate)
                .ToListAsync();
        }

        public async Task<Election?> GetElectionWithCandidatesAsync(int electionId)
        {
            return await _context.Elections
                .Include(e => e.Candidates)
                .FirstOrDefaultAsync(e => e.Id == electionId && !e.IsDeleted);
        }

        public async Task<Election?> GetElectionWithResultsAsync(int electionId)
        {
            return await _context.Elections
                .Include(e => e.Candidates)
                .ThenInclude(c => c.Votes)
                .FirstOrDefaultAsync(e => e.Id == electionId && !e.IsDeleted);
        }

        public async Task<int> GetTotalVotesAsync(int electionId)
        {
            return await _context.Votes.CountAsync(v => v.ElectionId == electionId);
        }

        public async Task<int> CountActiveElectionsAsync(int companyId)
        {
            return await _context.Elections
                .CountAsync(e => e.CompanyId == companyId && e.IsActive && !e.IsDeleted);
        }

        public async Task<IEnumerable<Election>> GetElectionsByCompanyAsync(int companyId)
        {
            return await _context.Elections
                .Where(e => e.CompanyId == companyId && !e.IsDeleted)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }
    }
}
