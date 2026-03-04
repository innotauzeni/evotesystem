using EVote.Core.Entities;

namespace EVote.Core.Interfaces
{
    public interface IVoteRepository : IRepository<Vote>
    {
        Task<bool> HasUserVotedAsync(int electionId, string userId);
        Task<Vote?> GetVoteByUserAndElectionAsync(string userId, int electionId);
        Task<IEnumerable<Vote>> GetVotesByElectionAsync(int electionId);
        Task<IEnumerable<Vote>> GetVotesByUserAsync(string userId);
        Task<int> GetVoteCountByCandidateAsync(int candidateId);
        Task<IEnumerable<Candidate>> GetElectionResultsAsync(int electionId);
        Task<int> GetTotalVotesCountAsync();
    }
}
