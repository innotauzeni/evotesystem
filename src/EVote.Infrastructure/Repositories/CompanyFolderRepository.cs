using EVote.Core.Entities;
using EVote.Core.Interfaces;
using EVote.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EVote.Infrastructure.Repositories
{
    public class CompanyFolderRepository : Repository<CompanyFolder>, ICompanyFolderRepository
    {
        public CompanyFolderRepository(EVoteDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<CompanyFolder>> GetByCompanyIdAsync(int companyId)
        {
            return await _context.CompanyFolders
                .Include(f => f.SubFolders)
                .Include(f => f.Files)
                .Where(f => f.CompanyId == companyId && !f.IsDeleted)
                .OrderBy(f => f.Name)
                .ToListAsync();
        }

        public async Task<CompanyFolder?> GetByPathAsync(int companyId, string folderPath)
        {
            return await _context.CompanyFolders
                .Include(f => f.Files)
                .FirstOrDefaultAsync(f => f.CompanyId == companyId && 
                                         f.FolderPath == folderPath && 
                                         !f.IsDeleted);
        }

        public async Task<IEnumerable<CompanyFolder>> GetRootFoldersAsync(int companyId)
        {
            return await _context.CompanyFolders
                .Include(f => f.SubFolders)
                .Where(f => f.CompanyId == companyId && 
                           f.ParentFolderId == null && 
                           !f.IsDeleted)
                .OrderBy(f => f.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<CompanyFolder>> GetByParentIdAsync(int parentFolderId)
        {
            return await _context.CompanyFolders
                .Include(f => f.SubFolders)
                .Include(f => f.Files)
                .Where(f => f.ParentFolderId == parentFolderId && !f.IsDeleted)
                .OrderBy(f => f.Name)
                .ToListAsync();
        }

        public async Task<long> GetTotalStorageByCompanyIdAsync(int companyId)
        {
            return await _context.CompanyFolders
                .Where(f => f.CompanyId == companyId && !f.IsDeleted)
                .SumAsync(f => f.TotalSizeBytes);
        }

        public async Task<long> GetTotalFileCountByCompanyIdAsync(int companyId)
        {
            return await _context.CompanyFolders
                .Where(f => f.CompanyId == companyId && !f.IsDeleted)
                .SumAsync(f => f.FileCount);
        }
    }
}
