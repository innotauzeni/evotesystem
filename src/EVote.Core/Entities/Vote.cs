using EVote.Core.Common;

namespace EVote.Core.Entities
{
    /// <summary>
    /// Represents a vote cast by a user for a candidate in an election
    /// </summary>
    public class Vote : BaseEntity
    {
        public int ElectionId { get; set; }
        public int CandidateId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime VotedAt { get; set; } = DateTime.UtcNow;
        public string? IPAddress { get; set; }

        // Navigation properties
        public Election Election { get; set; } = null!;
        public Candidate Candidate { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
    }
}
