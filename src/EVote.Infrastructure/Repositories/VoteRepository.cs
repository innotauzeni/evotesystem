using EVote.Core.Entities;
using EVote.Core.Interfaces;
using EVote.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EVote.Infrastructure.Repositories
{
    public class VoteRepository : Repository<Vote>, IVoteRepository
    {
        public VoteRepository(EVoteDbContext context) : base(context)
        {
        }

        public async Task<bool> HasUserVotedAsync(int electionId, string userId)
        {
            return await _context.Votes
                .AnyAsync(v => v.ElectionId == electionId && v.UserId == userId);
        }

        public async Task<Vote?> GetVoteByUserAndElectionAsync(string userId, int electionId)
        {
            return await _context.Votes
                .FirstOrDefaultAsync(v => v.ElectionId == electionId && v.UserId == userId);
        }

        public async Task<IEnumerable<Vote>> GetVotesByElectionAsync(int electionId)
        {
            return await _context.Votes
                .Where(v => v.ElectionId == electionId)
                .Include(v => v.User)
                .Include(v => v.Candidate)
                .OrderByDescending(v => v.VotedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Vote>> GetVotesByUserAsync(string userId)
        {
            return await _context.Votes
                .Where(v => v.UserId == userId)
                .Include(v => v.Election)
                .Include(v => v.Candidate)
                .OrderByDescending(v => v.VotedAt)
                .ToListAsync();
        }

        public async Task<int> GetVoteCountByCandidateAsync(int candidateId)
        {
            return await _context.Votes.CountAsync(v => v.CandidateId == candidateId);
        }

        public async Task<IEnumerable<Candidate>> GetElectionResultsAsync(int electionId)
        {
            return await _context.Candidates
                .Where(c => c.ElectionId == electionId && !c.IsDeleted)
                .Include(c => c.Votes)
                .OrderByDescending(c => c.VoteCount)
                .ToListAsync();
        }

        public async Task<int> GetTotalVotesCountAsync()
        {
            return await _context.Votes.CountAsync();
        }
    }
}
