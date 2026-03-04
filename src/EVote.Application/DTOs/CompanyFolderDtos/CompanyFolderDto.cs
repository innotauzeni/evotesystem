namespace EVote.Application.DTOs.CompanyFolderDtos
{
    public class CompanyFolderDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        // Folder path for organization
        public string FolderPath { get; set; } = string.Empty;
        public int? ParentFolderId { get; set; }
        public string? ParentFolderName { get; set; }
        
        // Storage tracking
        public long TotalSizeBytes { get; set; }
        public long FileCount { get; set; }
        public string TotalSizeFormatted { get; set; } = string.Empty;
        
        // Folder settings
        public bool IsActive { get; set; }
        public long? MaxSizeBytes { get; set; }
        public string? MaxSizeFormatted { get; set; }
        public bool IsPublic { get; set; }
        
        // Folder type
        public string FolderType { get; set; } = string.Empty;
        
        // Created/Updated
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Subfolders and Files count
        public int SubFolderCount { get; set; }
    }
}
