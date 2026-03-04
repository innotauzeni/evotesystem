using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EVote.Infrastructure.Data
{
    public class EVoteDbContextFactory : IDesignTimeDbContextFactory<EVoteDbContext>
    {
        public EVoteDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<EVoteDbContext>();
            
            // Use the default connection string from appsettings.json
            // In a real scenario, you would configure this properly
            var connectionString = "Server=localhost;Database=EVoteDb;User=root;Password=;SslMode=None;";
            
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            
            return new EVoteDbContext(optionsBuilder.Options);
        }
    }
}
