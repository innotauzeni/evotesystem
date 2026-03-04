using EVote.Core.Common;

namespace EVote.Core.Entities
{
    /// <summary>
    /// Represents a folder for company file uploads to track storage usage
    /// </summary>
    public class CompanyFolder : BaseEntity
    {
        public int CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        
        // Folder path for organization
        public string FolderPath { get; set; } = string.Empty;
        public int? ParentFolderId { get; set; }
        
        // Storage tracking
        public long TotalSizeBytes { get; set; }
        public long FileCount { get; set; }
        
        // Folder settings
        public bool IsActive { get; set; } = true;
        public long? MaxSizeBytes { get; set; } // Quota limit for this folder
        public bool IsPublic { get; set; } = false;
        
        // Folder type
        public FolderType FolderType { get; set; } = FolderType.General;
        public string? Metadata { get; set; } // JSON for additional settings
        
        // Navigation properties
        public Company? Company { get; set; }
        public CompanyFolder? ParentFolder { get; set; }
        public ICollection<CompanyFolder> SubFolders { get; set; } = new List<CompanyFolder>();
        public ICollection<CompanyFile> Files { get; set; } = new List<CompanyFile>();
    }

    /// <summary>
    /// Represents a file uploaded by a company
    /// </summary>
    public class CompanyFile : BaseEntity
    {
        public int FolderId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string? OriginalFileName { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        
        // File metadata
        public string? Description { get; set; }
        public string? Tags { get; set; } // Comma-separated tags
        
        // Upload tracking
        public DateTime UploadedDate { get; set; } = DateTime.UtcNow;
        public string? UploadedByUserId { get; set; }
        public string? IpAddress { get; set; }
        
        // File status
        public bool IsActive { get; set; } = true;
        public new bool IsDeleted { get; set; } = false;
        public DateTime? DeletedDate { get; set; }
        public string? DeletedByUserId { get; set; }
        
        // Versioning (for future use)
        public int Version { get; set; } = 1;
        public int? PreviousVersionId { get; set; }
        
        // Navigation properties
        public CompanyFolder? Folder { get; set; }
        public ApplicationUser? UploadedByUser { get; set; }
    }

    public enum FolderType
    {
        General = 0,
        ElectionDocuments = 1,
        VoterDocuments = 2,
        CandidateDocuments = 3,
        Results = 4,
        Reports = 5,
        Templates = 6,
        Images = 7,
        Videos = 8,
        Archives = 9
    }
}
