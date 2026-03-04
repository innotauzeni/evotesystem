namespace EVote.Application.DTOs.VoteDtos
{
    public class VoteDto
    {
        public int Id { get; set; }
        public int ElectionId { get; set; }
        public string ElectionTitle { get; set; } = string.Empty;
        public string ElectionName { get; set; } = string.Empty;
        public DateTime? ElectionDate { get; set; }
        
        public int CandidateId { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string CandidateFullName { get; set; } = string.Empty;
        public string? CandidateImageUrl { get; set; }
        public string? CandidateParty { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        public DateTime VotedAt { get; set; }
        public DateTime VoteDate { get; set; }
        public string? IPAddress { get; set; }
        
        public bool IsVerified { get; set; } = false;
    }
}
