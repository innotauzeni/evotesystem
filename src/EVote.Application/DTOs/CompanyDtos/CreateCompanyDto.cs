using Microsoft.AspNetCore.Http;

namespace EVote.Application.DTOs.CompanyDtos
{
    public class CreateCompanyDto
    {
        // Basic Info
        public string Name { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        
        // Registration
        public string? RegistrationNumber { get; set; }
        public string? CompanySize { get; set; }
        public string? Website { get; set; }
        
        // Logo upload
        public IFormFile? Logo { get; set; }
        public IFormFile? LogoFile { get; set; }
        
        // Website & Contact
        public string? WebsiteUrl { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        
        // Company Details
        public string? Industry { get; set; }
        public int? EmployeeCount { get; set; }
        public string? TaxId { get; set; }
        public string? ExternalId { get; set; }
        
        // Contact Person
        public string? ContactPersonName { get; set; }
        public string? ContactPersonEmail { get; set; }
        public string? ContactPersonPhone { get; set; }
        
        // Admin Information
        public string AdminFirstName { get; set; } = string.Empty;
        public string AdminLastName { get; set; } = string.Empty;
        public string AdminEmail { get; set; } = string.Empty;
        public string AdminPhone { get; set; } = string.Empty;
        public string AdminPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;

        
        // Verification Settings
        public bool UseExternalVerification { get; set; } = false;
        public string? VerificationApiUrl { get; set; }
        public string? VerificationApiKey { get; set; }
        public string? VoterVerificationType { get; set; }
        public string? AllowedEmailDomains { get; set; }
        
        // Voting Settings
        public string? ElectionType { get; set; }
        public bool AllowProxyVoting { get; set; } = false;
        public bool RequireTwoFactorAuth { get; set; } = false;
        public bool EnableAuditTrail { get; set; } = false;
        public int DataRetentionDays { get; set; } = 365;
        
        // Branding
        public string? PrimaryColor { get; set; }
        public string? SecondaryColor { get; set; }
        
        // Terms & Privacy
        public bool AcceptTerms { get; set; } = false;
        public bool AcceptPrivacyPolicy { get; set; } = false;
    }

    public class CompanyOnboardingStepDto
    {
        public int StepNumber { get; set; }
        public string StepName { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public DateTime? CompletedDate { get; set; }
    }

    public class CompleteOnboardingDto
    {
        public int CompanyId { get; set; }
        public int CurrentStep { get; set; }
        public Dictionary<string, object> StepData { get; set; } = new Dictionary<string, object>();
    }
}
