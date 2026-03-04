using EVote.Core.Common;

namespace EVote.Core.Entities
{
    /// <summary>
    /// Represents a candidate in an election
    /// </summary>
    public class Candidate : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        // Image fields
        public string? PhotoUrl { get; set; }
        public string? ImagePublicId { get; set; } // For cloud storage (Cloudinary)
        
        // Qualification fields
        public string? HighestQualification { get; set; }
        public string? Institution { get; set; }
        public int? GraduationYear { get; set; }
        
        // Professional background
        public string? CurrentPosition { get; set; }
        public string? CurrentOrganization { get; set; }
        public int? YearsOfExperience { get; set; }
        public string? ProfessionalBackground { get; set; } // JSON or text field for detailed background
        
        // Political/History fields
        public string? PoliticalAffiliation { get; set; }
        public string? PreviousPositions { get; set; }
        public string? Achievements { get; set; }
        public string? VisionStatement { get; set; }
        
        // Campaign info
        public string? CampaignSlogan { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? SocialMediaLinks { get; set; } // JSON field
        
        // Status
        public CandidateStatus Status { get; set; } = CandidateStatus.Pending;
        public DateTime? ApprovedDate { get; set; }
        public string? ApprovedBy { get; set; }
        
        public int ElectionId { get; set; }
        public int VoteCount { get; set; } = 0;

        // Navigation properties
        public Election Election { get; set; } = null!;
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }

    public enum CandidateStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Withdrawn = 3
    }
}
