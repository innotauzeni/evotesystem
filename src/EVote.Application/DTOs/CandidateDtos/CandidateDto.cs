namespace EVote.Application.DTOs.CandidateDtos
{
    public class CandidateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        // Personal Information
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        
        // Image fields
        public string? PhotoUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImagePublicId { get; set; }
        
        // Qualification fields
        public string? HighestQualification { get; set; }
        public string? Qualifications { get; set; }
        public string? Qualification { get; set; }
        public string? Institution { get; set; }
        public int? GraduationYear { get; set; }
        
        // Professional background
        public string? CurrentPosition { get; set; }
        public string? Position { get; set; }
        public string? CurrentOrganization { get; set; }
        public int? YearsOfExperience { get; set; }
        public string? ProfessionalBackground { get; set; }
        public string? Background { get; set; }
        
        // Political/History fields
        public string? PoliticalAffiliation { get; set; }
        public string? PoliticalHistory { get; set; }
        public string? History { get; set; }
        public string? PreviousPositions { get; set; }
        public string? Achievements { get; set; }
        public string? VisionStatement { get; set; }
        
        // Party Information
        public string? PartyName { get; set; }
        public string? Party { get; set; }
        public string? PartySymbol { get; set; }
        
        // Campaign info
        public string? Manifesto { get; set; }
        public string? CampaignSlogan { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? SocialMediaLinks { get; set; }
        
        // Social Media (individual properties for easier access)
        public string? Twitter { get; set; }
        public string? Facebook { get; set; }
        public string? Instagram { get; set; }
        
        // Status and Approval
        public string Status { get; set; } = "Pending";
        public bool IsActive { get; set; } = true;
        public bool IsApproved { get; set; } = false;
        public DateTime? ApprovedDate { get; set; }
        public string? ApprovedBy { get; set; }
        
        // Election Information
        public int ElectionId { get; set; }
        public string? ElectionName { get; set; }
        
        // Vote Information
        public int VoteCount { get; set; }
        public int TotalVotes { get; set; }
        public decimal Percentage { get; set; }
        
        // Document URLs
        public string? IDDocumentUrl { get; set; }
        public string? CertificateUrl { get; set; }
        
        // Timestamps
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
