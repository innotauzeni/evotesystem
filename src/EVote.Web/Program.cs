using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EVote.Core.Entities;
using EVote.Infrastructure.Data;
using EVote.Core.Interfaces;
using EVote.Infrastructure;
using EVote.Infrastructure.Repositories;
using EVote.Application.Services;
using AutoMapper;
using EVote.Application.MappingProfiles;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure MySQL Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<EVoteDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Add Identity Services
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    
    // User settings
    options.User.RequireUniqueEmail = true;
    
    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<EVoteDbContext>()
.AddDefaultTokenProviders();

// Register UserManager explicitly for UnitOfWork
builder.Services.AddScoped<UserManager<ApplicationUser>>();

// Register Unit of Work and Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IElectionRepository, ElectionRepository>();
builder.Services.AddScoped<ICandidateRepository, CandidateRepository>();
builder.Services.AddScoped<IVoteRepository, VoteRepository>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<IQuotationRepository, QuotationRepository>();
builder.Services.AddScoped<ICompanyFolderRepository, CompanyFolderRepository>();

// Register Services
builder.Services.AddScoped<CompanyService>();
builder.Services.AddScoped<ElectionService>();
builder.Services.AddScoped<CandidateService>();
builder.Services.AddScoped<VoteService>();
builder.Services.AddScoped<InvoiceService>();
builder.Services.AddScoped<QuotationService>();
builder.Services.AddScoped<CompanyFolderService>();
builder.Services.AddScoped<PdfService>();

// Register Background Services
builder.Services.AddHostedService<ElectionBackgroundService>();

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Add session for temp data
builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Seed initial data
await SeedDataAsync(app);

app.Run();

async Task SeedDataAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<EVoteDbContext>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

    // Ensure database is created
    await context.Database.EnsureCreatedAsync();

    // Create roles
    var roles = new[] { "SuperAdmin", "Owner", "CompanyAdmin", "ElectionManager", "Voter" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Create super admin/owner user if not exists
    var ownerEmail = "owner@evote.com";
    var owner = await userManager.FindByEmailAsync(ownerEmail);
    if (owner == null)
    {
        owner = new ApplicationUser
        {
            Email = ownerEmail,
            UserName = ownerEmail,
            FirstName = "System",
            LastName = "Owner",
            EmailConfirmed = true,
            IsActive = true,
            VerificationStatus = VerificationStatus.Verified
        };
        
        var result = await userManager.CreateAsync(owner, "Owner123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(owner, "SuperAdmin");
            await userManager.AddToRoleAsync(owner, "Owner");
        }
    }

    // Create sample companies if none exist
    var companies = await unitOfWork.Companies.GetAllAsync();
    if (!companies.Any())
    {
        var sampleCompanies = new List<Company>
        {
            new Company
            {
                Name = "Acme Corporation",
                Description = "Leading technology solutions provider",
                Email = "contact@acme.com",
                PhoneNumber = "+27-11-123-4567",
                Address = "123 Main Street, Johannesburg",
                City = "Johannesburg",
                State = "Gauteng",
                Country = "South Africa",
                PostalCode = "2001",
                ContactPersonName = "John Smith",
                ContactPersonEmail = "john.smith@acme.com",
                ContactPersonPhone = "+27-82-123-4567",
                Industry = "Technology",
                EmployeeCount = 250,
                TaxId = "ZA1234567890",
                IsActive = true,
                IsVerified = true,
                VerifiedDate = DateTime.UtcNow,
                SubscriptionTier = SubscriptionTier.Professional,
                SubscriptionExpiresAt = DateTime.UtcNow.AddYears(1)
            },
            new Company
            {
                Name = "Global Voting Services",
                Description = "Professional election management services",
                Email = "info@globalvoting.co.za",
                PhoneNumber = "+27-21-555-1234",
                Address = "456 Corporate Avenue, Cape Town",
                City = "Cape Town",
                State = "Western Cape",
                Country = "South Africa",
                PostalCode = "8001",
                ContactPersonName = "Jane Doe",
                ContactPersonEmail = "jane.doe@globalvoting.co.za",
                ContactPersonPhone = "+27-83-555-9876",
                Industry = "Consulting",
                EmployeeCount = 50,
                TaxId = "ZA9876543210",
                IsActive = true,
                IsVerified = true,
                VerifiedDate = DateTime.UtcNow,
                SubscriptionTier = SubscriptionTier.Basic,
                SubscriptionExpiresAt = DateTime.UtcNow.AddMonths(6)
            },
            new Company
            {
                Name = "EduVote Solutions",
                Description = "Educational institution voting systems",
                Email = "support@eduvote.ac.za",
                PhoneNumber = "+27-31-777-8888",
                Address = "789 University Road, Durban",
                City = "Durban",
                State = "KwaZulu-Natal",
                Country = "South Africa",
                PostalCode = "4001",
                ContactPersonName = "Prof. Albert Mkhize",
                ContactPersonEmail = "albert.mkhize@eduvote.ac.za",
                ContactPersonPhone = "+27-84-777-1111",
                Industry = "Education",
                EmployeeCount = 100,
                TaxId = "ZA5555555555",
                IsActive = true,
                IsVerified = true,
                VerifiedDate = DateTime.UtcNow,
                SubscriptionTier = SubscriptionTier.Enterprise,
                SubscriptionExpiresAt = DateTime.UtcNow.AddYears(2)
            }
        };

        foreach (var company in sampleCompanies)
        {
            await unitOfWork.Companies.AddAsync(company);
        }
        await unitOfWork.CompleteAsync();

        // Create company admins for each company
        var companyAdmins = new List<ApplicationUser>
        {
            new ApplicationUser
            {
                Email = "admin@acme.com",
                UserName = "admin@acme.com",
                FirstName = "Admin",
                LastName = "Acme",
                EmailConfirmed = true,
                IsActive = true,
                VerificationStatus = VerificationStatus.Verified,
                CompanyId = companies.FirstOrDefault(c => c.Name == "Acme Corporation")?.Id ?? 1
            },
            new ApplicationUser
            {
                Email = "admin@globalvoting.co.za",
                UserName = "admin@globalvoting.co.za",
                FirstName = "Admin",
                LastName = "GlobalVoting",
                EmailConfirmed = true,
                IsActive = true,
                VerificationStatus = VerificationStatus.Verified,
                CompanyId = companies.FirstOrDefault(c => c.Name == "Global Voting Services")?.Id ?? 2
            },
            new ApplicationUser
            {
                Email = "admin@eduvote.ac.za",
                UserName = "admin@eduvote.ac.za",
                FirstName = "Admin",
                LastName = "EduVote",
                EmailConfirmed = true,
                IsActive = true,
                VerificationStatus = VerificationStatus.Verified,
                CompanyId = companies.FirstOrDefault(c => c.Name == "EduVote Solutions")?.Id ?? 3
            }
        };

        foreach (var admin in companyAdmins)
        {
            var result = await userManager.CreateAsync(admin, "Company123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "CompanyAdmin");
            }
        }

        // Create company folders for each company
        var allCompanies = await unitOfWork.Companies.GetAllAsync();
        foreach (var company in allCompanies)
        {
            var folders = new List<CompanyFolder>
            {
                new CompanyFolder
                {
                    CompanyId = company.Id,
                    Name = "General Documents",
                    Description = "General company documents",
                    FolderPath = "general",
                    TotalSizeBytes = 0,
                    FileCount = 0,
                    IsActive = true,
                    FolderType = FolderType.General
                },
                new CompanyFolder
                {
                    CompanyId = company.Id,
                    Name = "Election Documents",
                    Description = "Documents related to elections",
                    FolderPath = "elections",
                    TotalSizeBytes = 0,
                    FileCount = 0,
                    IsActive = true,
                    FolderType = FolderType.ElectionDocuments
                },
                new CompanyFolder
                {
                    CompanyId = company.Id,
                    Name = "Results",
                    Description = "Election results and reports",
                    FolderPath = "results",
                    TotalSizeBytes = 0,
                    FileCount = 0,
                    IsActive = true,
                    FolderType = FolderType.Results
                }
            };

            foreach (var folder in folders)
            {
                await unitOfWork.CompanyFolders.AddAsync(folder);
            }
        }
        await unitOfWork.CompleteAsync();
    }
}
