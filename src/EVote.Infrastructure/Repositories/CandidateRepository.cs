using EVote.Core.Entities;
using EVote.Core.Interfaces;
using EVote.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EVote.Infrastructure.Repositories
{
    public class CandidateRepository : Repository<Candidate>, ICandidateRepository
    {
        public CandidateRepository(EVoteDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Candidate>> GetCandidatesByElectionAsync(int electionId)
        {
            return await _context.Candidates
                .Where(c => c.ElectionId == electionId && !c.IsDeleted)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Candidate?> GetCandidateWithVotesAsync(int candidateId)
        {
            return await _context.Candidates
                .Include(c => c.Votes)
                .FirstOrDefaultAsync(c => c.Id == candidateId && !c.IsDeleted);
        }

        public async Task UpdateVoteCountAsync(int candidateId)
        {
            var candidate = await _context.Candidates.FindAsync(candidateId);
            if (candidate != null)
            {
                candidate.VoteCount = await _context.Votes.CountAsync(v => v.CandidateId == candidateId);
                await base.SaveChangesAsync();
            }
        }

        public async Task<int> CountByCompanyAsync(int companyId)
        {
            return await _context.Candidates
                .Include(c => c.Election)
                .Where(c => c.Election.CompanyId == companyId && !c.IsDeleted)
                .CountAsync();
        }
    }
}
