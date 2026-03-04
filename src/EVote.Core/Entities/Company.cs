using EVote.Core.Common;

namespace EVote.Core.Entities
{
    /// <summary>
    /// Represents a company/organization that can manage elections
    /// </summary>
    public class Company : BaseEntity
    {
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
        public bool IsActive { get; set; } = true;
        public bool IsVerified { get; set; } = false;
        public DateTime? VerifiedDate { get; set; }
        public string? VerifiedBy { get; set; }
        
        // Company Settings
        public string? Industry { get; set; }
        public int? EmployeeCount { get; set; }
        public string? TaxId { get; set; } // For verification
        public string? ExternalId { get; set; } // ID from external verification system
        
        // Voter Verification API Settings
        public string? VerificationApiUrl { get; set; }
        public string? VerificationApiKey { get; set; }
        public bool UseExternalVerification { get; set; } = false;
        
        // Branding
        public string? PrimaryColor { get; set; }
        public string? SecondaryColor { get; set; }
        public string? BrandLogoUrl { get; set; }
        
        // Contact Person
        public string? ContactPersonName { get; set; }
        public string? ContactPersonEmail { get; set; }
        public string? ContactPersonPhone { get; set; }
        
        // Subscription/Tier
        public SubscriptionTier SubscriptionTier { get; set; } = SubscriptionTier.Free;
        public DateTime? SubscriptionExpiresAt { get; set; }

        // Navigation properties
        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
        public ICollection<Election> Elections { get; set; } = new List<Election>();
    }

    public enum OnboardingStatus
    {
        NotStarted = 0,
        InProgress = 1,
        Completed = 2,
        Suspended = 3
    }

    public enum SubscriptionTier
    {
        Free = 0,
        Basic = 1,
        Professional = 2,
        Enterprise = 3
    }
}
