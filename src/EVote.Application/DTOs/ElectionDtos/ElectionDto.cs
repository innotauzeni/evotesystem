using EVote.Application.DTOs.CandidateDtos;

namespace EVote.Application.DTOs.ElectionDtos
{
    public class ElectionDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CompanyId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsPublished { get; set; }
        public bool AllowMultipleVotes { get; set; }
        public bool ShowRealTimeResults { get; set; }
        public int TotalVotes { get; set; }
        public int? WinnerId { get; set; }
        
        // Navigation properties for views
        public ICollection<CandidateDto>? Candidates { get; set; }
    }
}
