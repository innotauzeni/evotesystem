namespace EVote.Application.DTOs.UserDtos
{
    public class VoterRegistrationDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        
        // Address
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        
        // Company Information (for company-linked voters)
        public int CompanyId { get; set; }
        public string? EmployeeId { get; set; }
        public string? Department { get; set; }
        public string? JobTitle { get; set; }
        
        // Additional properties referenced in views
        public DateTime? StartDate { get; set; }
        public string? VerificationMethod { get; set; }
        public string? VerificationToken { get; set; }
        public string? ExternalVerificationId { get; set; }
        public bool TermsAccepted { get; set; }
        public bool DataConsent { get; set; }
        
        // Consent
        public bool AcceptTerms { get; set; }
        public bool AcceptPrivacyPolicy { get; set; }
    }

    public class VoterVerificationDto
    {
        public string Email { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public string? EmployeeId { get; set; }
        public string? TaxId { get; set; }
        public Dictionary<string, string>? AdditionalFields { get; set; }
    }

    public class VoterVerificationResponseDto
    {
        public bool IsValid { get; set; }
        public string? Message { get; set; }
        public string? VerificationId { get; set; }
        public Dictionary<string, object>? Metadata { get; set; }
    }

    public class BulkVoterImportDto
    {
        public int CompanyId { get; set; }
        public List<VoterImportRow> Voters { get; set; } = new List<VoterImportRow>();
    }

    public class VoterImportRow
    {
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? EmployeeId { get; set; }
        public string? Department { get; set; }
        public string? JobTitle { get; set; }
        public string? PhoneNumber { get; set; }
    }

    public class BulkImportResultDto
    {
        public int TotalRows { get; set; }
        public int SuccessfulImports { get; set; }
        public int FailedImports { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public List<string> SuccessEmails { get; set; } = new List<string>();
    }
}
