using Microsoft.AspNetCore.Http;

namespace EVote.Web.Models
{
    public class VoterRegistrationViewModel
    {
        // Company Verification
        public string CompanyRegistrationNumber { get; set; } = string.Empty;
        public string CompanyId { get; set; } = string.Empty;
        public string WorkEmail { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        
        // Personal Details
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PersonalEmail { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string NationalId { get; set; } = string.Empty;
        public string IdNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string EmployeeNumber { get; set; } = string.Empty;
        
        // Election
        public int? ElectionId { get; set; }
        
        // Verification
        public IFormFile? VerificationDocument { get; set; }
        public bool AgreeToTerms { get; set; }
        public bool AgreeToDataProcessing { get; set; }
    }
}
