using Microsoft.AspNetCore.Http;

namespace EVote.Application.DTOs.CandidateDtos
{
    public class CreateCandidateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        // Personal Information
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        
        // Image upload
        public IFormFile? Photo { get; set; }
        public IFormFile? ImageFile { get; set; }
        
        // Qualification fields
        public string? HighestQualification { get; set; }
        public string? Qualifications { get; set; }
        public string? Institution { get; set; }
        public int? GraduationYear { get; set; }
        
        // Professional background
        public string? CurrentPosition { get; set; }
        public string? Position { get; set; }
        public string? CurrentOrganization { get; set; }
        public int? YearsOfExperience { get; set; }
        public string? ProfessionalBackground { get; set; }
        
        // Political/History fields
        public string? PoliticalAffiliation { get; set; }
        public string? PoliticalHistory { get; set; }
        public string? PreviousPositions { get; set; }
        public string? Achievements { get; set; }
        public string? VisionStatement { get; set; }
        
        // Party Information
        public string? PartyName { get; set; }
        public string? PartySymbol { get; set; }
        
        // Campaign info
        public string? Manifesto { get; set; }
        public string? CampaignSlogan { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? SocialMediaLinks { get; set; }
        
        // Document URLs
        public string? IDDocumentUrl { get; set; }
        public string? CertificateUrl { get; set; }
        
        public int ElectionId { get; set; }
    }
}
