namespace EVote.Web.Models
{
    public class CompanyAdminDashboardViewModel
    {
        public string CompanyId { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public int TotalElections { get; set; }
        public int ActiveElections { get; set; }
        public int TotalCandidates { get; set; }
        public int TotalVoters { get; set; }
        public int VerifiedVoters { get; set; }
        public int PendingVerifications { get; set; }
        public int TotalVotes { get; set; }
        public List<CompanyElectionSummary> RecentElections { get; set; } = new();
    }

    public class CompanyElectionSummary
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int CandidateCount { get; set; }
        public int VoteCount { get; set; }
        public bool HasVoted { get; set; }
    }

    public class VoterManagementViewModel
    {
        public string CompanyId { get; set; } = string.Empty;
        public List<VoterListItem> Voters { get; set; } = new();
        public int TotalCount { get; set; }
        public int VerifiedCount { get; set; }
        public int PendingCount { get; set; }
        public int RejectedCount { get; set; }
    }

    public class VoterListItem
    {
        public string UserId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? RegisteredAt { get; set; }
        public DateTime? VerifiedAt { get; set; }
    }

    public class ImportVotersViewModel
    {
        public string CompanyId { get; set; } = string.Empty;
        public IFormFile? CsvFile { get; set; }
        public List<string> Errors { get; set; } = new();
        public int ImportedCount { get; set; }
        public int FailedCount { get; set; }
    }

    public class CandidateManagementViewModel
    {
        public string ElectionId { get; set; } = string.Empty;
        public string ElectionName { get; set; } = string.Empty;
        public List<CandidateListItem> Candidates { get; set; } = new();
    }

    public class CandidateListItem
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? PhotoUrl { get; set; }
        public string PartyName { get; set; } = string.Empty;
        public string QualificationSummary { get; set; } = string.Empty;
        public int VoteCount { get; set; }
    }

    public class CreateCandidateViewModel
    {
        public string ElectionId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PartyName { get; set; } = string.Empty;
        public string? Biography { get; set; }
        public string? Qualification { get; set; }
        public string? Background { get; set; }
        public string? History { get; set; }
        public string? Manifesto { get; set; }
        public IFormFile? Photo { get; set; }
    }
}
