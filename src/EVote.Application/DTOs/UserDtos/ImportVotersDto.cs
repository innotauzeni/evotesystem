using Microsoft.AspNetCore.Http;

namespace EVote.Application.DTOs.UserDtos
{
    public class ImportVotersDto
    {
        public int CompanyId { get; set; }
        public IFormFile? File { get; set; }
        public string? VerificationMethod { get; set; }
    }
}
