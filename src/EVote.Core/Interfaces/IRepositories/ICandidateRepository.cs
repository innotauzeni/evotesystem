using EVote.Core.Entities;

namespace EVote.Core.Interfaces
{
    public interface ICandidateRepository : IRepository<Candidate>
    {
        Task<IEnumerable<Candidate>> GetCandidatesByElectionAsync(int electionId);
        Task<Candidate?> GetCandidateWithVotesAsync(int candidateId);
        Task UpdateVoteCountAsync(int candidateId);
        Task<int> CountByCompanyAsync(int companyId);
    }
}
