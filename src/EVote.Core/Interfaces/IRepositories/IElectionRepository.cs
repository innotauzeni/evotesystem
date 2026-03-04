using EVote.Core.Entities;

namespace EVote.Core.Interfaces
{
    public interface IElectionRepository : IRepository<Election>
    {
        Task<IEnumerable<Election>> GetActiveElectionsByCompanyAsync(int companyId);
        Task<IEnumerable<Election>> GetPublishedElectionsByCompanyAsync(int companyId);
        Task<Election?> GetElectionWithCandidatesAsync(int electionId);
        Task<Election?> GetElectionWithResultsAsync(int electionId);
        Task<int> GetTotalVotesAsync(int electionId);
        Task<int> CountActiveElectionsAsync(int companyId);
        Task<IEnumerable<Election>> GetElectionsByCompanyAsync(int companyId);
    }
}
