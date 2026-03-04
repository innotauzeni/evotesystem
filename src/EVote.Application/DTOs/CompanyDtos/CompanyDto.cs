using EVote.Core.Entities;

namespace EVote.Application.DTOs.CompanyDtos
{
    public class CompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? LogoUrl { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        
        // Onboarding & Setup
        public OnboardingStatus OnboardingStatus { get; set; } = OnboardingStatus.NotStarted;
        public int? OnboardingStep { get; set; }
        public DateTime? OnboardingCompletedDate { get; set; }
        
        // Verification & Settings
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
        public DateTime? VerifiedDate { get; set; }
        
        // Company Settings
        public string? Industry { get; set; }
        public int? EmployeeCount { get; set; }
        
        // Branding
        public string? PrimaryColor { get; set; }
        public string? SecondaryColor { get; set; }
        public string? BrandLogoUrl { get; set; }
        
        // Contact Person
        public string? ContactPersonName { get; set; }
        public string? ContactPersonEmail { get; set; }
        public string? ContactPersonPhone { get; set; }
        
        // Subscription
        public SubscriptionTier SubscriptionTier { get; set; } = SubscriptionTier.Free;
        public DateTime? SubscriptionExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}