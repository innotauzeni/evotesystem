using Microsoft.AspNetCore.Http;

namespace EVote.Web.Models
{
    public class CandidateImportViewModel
    {
        public string ElectionId { get; set; } = string.Empty;
        public IFormFile? ExcelFile { get; set; }
        public bool HasHeaderRow { get; set; } = true;
        
        // Manual candidate entry
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PartyName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public IFormFile? ProfileImage { get; set; }
        public string Qualification { get; set; } = string.Empty;
        public string Background { get; set; } = string.Empty;
        public string Manifesto { get; set; } = string.Empty;
    }
}
