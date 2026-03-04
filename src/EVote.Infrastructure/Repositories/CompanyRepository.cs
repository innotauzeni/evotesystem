using EVote.Core.Entities;
using EVote.Core.Interfaces;
using EVote.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EVote.Infrastructure.Repositories
{
    public class CompanyRepository : Repository<Company>, ICompanyRepository
    {
        public CompanyRepository(EVoteDbContext context) : base(context)
        {
        }

        public async Task<Company?> GetByNameAsync(string name)
        {
            return await _context.Companies
                .FirstOrDefaultAsync(c => c.Name == name && !c.IsDeleted);
        }

        public async Task<IEnumerable<Company>> GetActiveCompaniesAsync()
        {
            return await _context.Companies
                .Where(c => c.IsActive && !c.IsDeleted)
                .ToListAsync();
        }

        public async Task UpdateCompanyLogoAsync(int companyId, string logoPath)
        {
            var company = await _context.Companies.FindAsync(companyId);
            if (company != null)
            {
                company.LogoUrl = logoPath;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetTotalUsersCountAsync(int companyId)
        {
            return await _context.Users
                .CountAsync(u => u.CompanyId == companyId && u.IsActive);
        }

        public async Task<IEnumerable<Election>> GetElectionsByCompanyAsync(int companyId)
        {
            return await _context.Elections
                .Where(e => e.CompanyId == companyId && !e.IsDeleted)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public async Task<string> GetCompanyNameByIdAsync(int companyId)
        {
            var company = await _context.Companies
                .Where(c => c.Id == companyId && !c.IsDeleted)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();
            return company ?? string.Empty;
        }
    }
}
