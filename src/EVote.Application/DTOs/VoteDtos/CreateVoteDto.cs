using System.ComponentModel.DataAnnotations;

namespace EVote.Application.DTOs.VoteDtos
{
    public class CreateVoteDto
    {
        [Required(ErrorMessage = "Election ID is required")]
        public int ElectionId { get; set; }

        [Required(ErrorMessage = "Candidate ID is required")]
        public int CandidateId { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        public string UserId { get; set; } = string.Empty;

        public string? IPAddress { get; set; }
    }
}
