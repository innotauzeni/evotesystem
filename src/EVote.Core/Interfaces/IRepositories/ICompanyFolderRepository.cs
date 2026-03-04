using EVote.Core.Entities;

namespace EVote.Core.Interfaces
{
    public interface ICompanyFolderRepository : IRepository<CompanyFolder>
    {
        Task<IEnumerable<CompanyFolder>> GetByCompanyIdAsync(int companyId);
        Task<CompanyFolder?> GetByPathAsync(int companyId, string folderPath);
        Task<IEnumerable<CompanyFolder>> GetRootFoldersAsync(int companyId);
        Task<IEnumerable<CompanyFolder>> GetByParentIdAsync(int parentFolderId);
        Task<long> GetTotalStorageByCompanyIdAsync(int companyId);
        Task<long> GetTotalFileCountByCompanyIdAsync(int companyId);
    }
}
