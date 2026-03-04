using System.ComponentModel.DataAnnotations;

namespace EVote.Application.DTOs.ElectionDtos
{
    public class CreateElectionDto
    {
        [Required(ErrorMessage = "Election title is required")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Company ID is required")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime EndDate { get; set; }

        public bool AllowMultipleVotes { get; set; } = false;
        public bool ShowRealTimeResults { get; set; } = true;
    }
}
