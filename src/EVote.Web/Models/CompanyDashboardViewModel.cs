using EVote.Application.DTOs.CompanyDtos;
using EVote.Application.DTOs.ElectionDtos;

namespace EVote.Web.Models;

public class CompanyDashboardViewModel
{
    public string? CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public CompanyDto? Company { get; set; }
    public int TotalEmployees { get; set; }
    public int TotalUsers { get; set; }
    public int RegisteredVoters { get; set; }
    public int PendingVerifications { get; set; }
    public int ActiveElections { get; set; }
    public int CompletedElections { get; set; }
    public List<ElectionDto>? Elections { get; set; }
}
