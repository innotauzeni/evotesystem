namespace EVote.Web.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalCompanies { get; set; }
        public int TotalElections { get; set; }
        public int TotalCandidates { get; set; }
        public int TotalVoters { get; set; }
        public int TotalVotes { get; set; }
        public List<ElectionSummary> RecentElections { get; set; } = new();
        public List<VoterVerificationRequest> PendingVerifications { get; set; } = new();
    }

    public class ElectionSummary
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CandidateCount { get; set; }
        public int VoteCount { get; set; }
    }

    public class VoterVerificationRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CompanyId { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
    }
}
