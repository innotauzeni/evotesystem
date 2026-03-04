using EVote.Core.Entities;

namespace EVote.Core.Interfaces
{
    public interface ICompanyRepository : IRepository<Company>
    {
        Task<Company?> GetByNameAsync(string name);
        Task<IEnumerable<Company>> GetActiveCompaniesAsync();
        Task UpdateCompanyLogoAsync(int companyId, string logoPath);
        Task<int> GetTotalUsersCountAsync(int companyId);
        Task<IEnumerable<Election>> GetElectionsByCompanyAsync(int companyId);
        Task<string> GetCompanyNameByIdAsync(int companyId);
    }
}
