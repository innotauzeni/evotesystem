using EVote.Application.DTOs.UserDtos;
using EVote.Application.DTOs.ElectionDtos;

namespace EVote.Web.Models;

public class VoterDashboardViewModel
{
    public string? UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? EmployeeId { get; set; }
    public string? Department { get; set; }
    public string? RegistrationStatus { get; set; }
    public DateTime? RegisteredAt { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public bool HasVoted { get; set; }
    public int AvailableElections { get; set; }
    public int CompletedElections { get; set; }
    public UserDto? Voter { get; set; }
    public List<ElectionDto>? ActiveElections { get; set; }
    public List<ElectionDto>? PendingElections { get; set; }
    
    public bool HasVotedInElection(int electionId)
    {
        // This would be implemented to check if the voter has voted in a specific election
        return false;
    }
}
