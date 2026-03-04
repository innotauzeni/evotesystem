using Microsoft.AspNetCore.Identity;
using EVote.Core.Common;

namespace EVote.Core.Entities
{
    /// <summary>
    /// Represents a user in the system who can vote or manage elections
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string? DisplayName { get; set; }
        
        // Profile
        public string? ProfileImageUrl { get; set; }
        public string? Bio { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        
        // Company Association
        public int? CompanyId { get; set; }
        public string? EmployeeId { get; set; } // Company employee ID
        public string? Department { get; set; }
        public string? JobTitle { get; set; }
        
        // Verification & Status
        public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;
        public DateTime? VerificationDate { get; set; }
        public string? VerifiedBy { get; set; }
        public string? VerificationNotes { get; set; }
        public string? ExternalVerificationId { get; set; } // ID from external verification system
        
        // Account Status
        public bool IsActive { get; set; } = true;
        public bool IsLockedOut { get; set; } = false;
        public DateTime? LockoutEndDate { get; set; }
        public int FailedLoginAttempts { get; set; } = 0;
        
        // Activity Tracking
        public DateTime? LastLoginDate { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public string? LastLoginIpAddress { get; set; }
        
        // Preferences
        public string? PreferredLanguage { get; set; } = "en";
        public string? Timezone { get; set; } = "UTC";
        public bool EmailNotificationsEnabled { get; set; } = true;
        public bool SmsNotificationsEnabled { get; set; } = false;
        
        // Consent & GDPR
        public bool HasAcceptedTerms { get; set; } = false;
        public DateTime? TermsAcceptedDate { get; set; }
        public bool HasAcceptedPrivacyPolicy { get; set; } = false;
        public DateTime? PrivacyPolicyAcceptedDate { get; set; }
        
        // Two-Factor Authentication
        public new bool TwoFactorEnabled { get; set; } = false;
        public string? TwoFactorSecret { get; set; }

        // Additional properties referenced in views
        public RegistrationStatus RegistrationStatus { get; set; } = RegistrationStatus.Pending;
        public DateTime? RegisteredAt { get; set; }
        public string? Role { get; set; }
        public bool IsVerified => VerificationStatus == VerificationStatus.Verified;
        public bool VerificationPending => VerificationStatus == VerificationStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Company? Company { get; set; }
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
        
        // Full name helper
        public string FullName => $"{FirstName} {LastName}".Trim();
    }

    public enum VerificationStatus
    {
        Pending = 0,
        InProgress = 1,
        Verified = 2,
        Rejected = 3,
        Expired = 4
    }

    public enum RegistrationStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }
}
