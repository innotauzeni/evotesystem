namespace EVote.Application.DTOs.CandidateDtos
{
    public class ImportCandidateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? HighestQualification { get; set; }
        public string? Institution { get; set; }
        public int? GraduationYear { get; set; }
        public string? CurrentPosition { get; set; }
        public string? CurrentOrganization { get; set; }
        public int? YearsOfExperience { get; set; }
        public string? ProfessionalBackground { get; set; }
        public string? PoliticalAffiliation { get; set; }
        public string? PreviousPositions { get; set; }
        public string? Achievements { get; set; }
        public string? VisionStatement { get; set; }
        public string? CampaignSlogan { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? SocialMediaLinks { get; set; }
    }

    public class ImportResultDto
    {
        public int TotalRows { get; set; }
        public int SuccessfulImports { get; set; }
        public int FailedImports { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public List<CandidateDto> ImportedCandidates { get; set; } = new List<CandidateDto>();
    }
}
