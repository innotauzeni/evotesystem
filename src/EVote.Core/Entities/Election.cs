using EVote.Core.Common;

namespace EVote.Core.Entities
{
    /// <summary>
    /// Represents an election managed by a company
    /// </summary>
    public class Election : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CompanyId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsPublished { get; set; } = false;
        public bool AllowMultipleVotes { get; set; } = false;
        public bool ShowRealTimeResults { get; set; } = true;
        public int? WinnerId { get; set; }

        // Navigation properties
        public Company Company { get; set; } = null!;
        public ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}
