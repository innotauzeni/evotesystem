using EVote.Application.DTOs.ElectionDtos;

namespace EVote.Web.Models;

public class VoterVerificationStatusViewModel
{
    public string? UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string? Email { get; set; }
    public string? EmployeeId { get; set; }
    public string? Department { get; set; }
    public string RegistrationStatus { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public DateTime? RegisteredAt { get; set; }
    public DateTime? SubmittedDate { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string? RejectionReason { get; set; }
    public List<ElectionDto>? ActiveElections { get; set; }
}
