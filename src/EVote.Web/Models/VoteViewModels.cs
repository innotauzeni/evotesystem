using EVote.Core.Entities;

namespace EVote.Web.Models
{
    public class CastVoteViewModel
    {
        public Election Election { get; set; } = null!;
        public List<Candidate> Candidates { get; set; } = new();
        public string UserId { get; set; } = string.Empty;
    }

    public class VoteConfirmationViewModel
    {
        public Election Election { get; set; } = null!;
        public Candidate Candidate { get; set; } = null!;
        public DateTime VotedAt { get; set; }
    }
}