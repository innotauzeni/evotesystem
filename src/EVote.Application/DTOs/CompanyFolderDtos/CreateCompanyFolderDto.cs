using System.ComponentModel.DataAnnotations;

namespace EVote.Application.DTOs.CompanyFolderDtos
{
    public class CreateCompanyFolderDto
    {
        [Required]
        public int CompanyId { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public string FolderPath { get; set; } = string.Empty;
        public int? ParentFolderId { get; set; }
        
        // Folder settings
        public bool IsActive { get; set; } = true;
        public long? MaxSizeBytes { get; set; }
        public bool IsPublic { get; set; } = false;
        
        // Folder type
        public string FolderType { get; set; } = "General";
    }
}
