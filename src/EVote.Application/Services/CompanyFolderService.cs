using AutoMapper;
using EVote.Application.DTOs.CompanyFolderDtos;
using EVote.Core.Entities;
using EVote.Core.Interfaces;

namespace EVote.Application.Services
{
    public class CompanyFolderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CompanyFolderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CompanyFolderDto>> GetAllFoldersAsync()
        {
            var folders = await _unitOfWork.CompanyFolders.GetAllAsync();
            return MapToDtoList(folders);
        }

        public async Task<CompanyFolderDto?> GetFolderByIdAsync(int id)
        {
            var folder = await _unitOfWork.CompanyFolders.GetByIdAsync(id);
            return folder == null ? null : MapToDto(folder);
        }

        public async Task<IEnumerable<CompanyFolderDto>> GetFoldersByCompanyIdAsync(int companyId)
        {
            var folders = await _unitOfWork.CompanyFolders.GetByCompanyIdAsync(companyId);
            return MapToDtoList(folders);
        }

        public async Task<IEnumerable<CompanyFolderDto>> GetRootFoldersAsync(int companyId)
        {
            var folders = await _unitOfWork.CompanyFolders.GetRootFoldersAsync(companyId);
            return MapToDtoList(folders);
        }

        public async Task<IEnumerable<CompanyFolderDto>> GetSubFoldersAsync(int parentFolderId)
        {
            var folders = await _unitOfWork.CompanyFolders.GetByParentIdAsync(parentFolderId);
            return MapToDtoList(folders);
        }

        public async Task<CompanyStorageInfoDto> GetCompanyStorageInfoAsync(int companyId)
        {
            var totalStorage = await _unitOfWork.CompanyFolders.GetTotalStorageByCompanyIdAsync(companyId);
            var totalFiles = await _unitOfWork.CompanyFolders.GetTotalFileCountByCompanyIdAsync(companyId);
            var folders = await _unitOfWork.CompanyFolders.GetByCompanyIdAsync(companyId);

            return new CompanyStorageInfoDto
            {
                CompanyId = companyId,
                TotalStorageBytes = totalStorage,
                TotalStorageFormatted = FormatBytes(totalStorage),
                TotalFileCount = totalFiles,
                FolderCount = folders.Count(),
                Folders = MapToDtoList(folders)
            };
        }

        public async Task<CompanyFolderDto> CreateFolderAsync(CreateCompanyFolderDto createFolderDto)
        {
            // Determine folder path
            string folderPath = createFolderDto.FolderPath;
            if (string.IsNullOrEmpty(folderPath))
            {
                folderPath = createFolderDto.Name.Replace(" ", "_").ToLower();
            }

            // If parent folder exists, prepend parent path
            if (createFolderDto.ParentFolderId.HasValue)
            {
                var parentFolder = await _unitOfWork.CompanyFolders.GetByIdAsync(createFolderDto.ParentFolderId.Value);
                if (parentFolder != null)
                {
                    folderPath = $"{parentFolder.FolderPath}/{folderPath}";
                }
            }

            Enum.TryParse<FolderType>(createFolderDto.FolderType, out var folderType);

            var folder = new CompanyFolder
            {
                CompanyId = createFolderDto.CompanyId,
                Name = createFolderDto.Name,
                Description = createFolderDto.Description,
                FolderPath = folderPath,
                ParentFolderId = createFolderDto.ParentFolderId,
                TotalSizeBytes = 0,
                FileCount = 0,
                IsActive = createFolderDto.IsActive,
                MaxSizeBytes = createFolderDto.MaxSizeBytes,
                IsPublic = createFolderDto.IsPublic,
                FolderType = folderType
            };

            await _unitOfWork.CompanyFolders.AddAsync(folder);
            await _unitOfWork.CompleteAsync();

            return MapToDto(folder);
        }

        public async Task<bool> UpdateFolderAsync(int id, CreateCompanyFolderDto updateFolderDto)
        {
            var folder = await _unitOfWork.CompanyFolders.GetByIdAsync(id);
            if (folder == null) return false;

            folder.Name = updateFolderDto.Name;
            folder.Description = updateFolderDto.Description;
            folder.IsActive = updateFolderDto.IsActive;
            folder.MaxSizeBytes = updateFolderDto.MaxSizeBytes;
            folder.IsPublic = updateFolderDto.IsPublic;

            _unitOfWork.CompanyFolders.Update(folder);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteFolderAsync(int id)
        {
            var folder = await _unitOfWork.CompanyFolders.GetByIdAsync(id);
            if (folder == null) return false;

            // Soft delete
            folder.IsDeleted = true;
            _unitOfWork.CompanyFolders.Update(folder);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task UpdateFolderStorageAsync(int folderId, long sizeBytes, bool isAdding = true)
        {
            var folder = await _unitOfWork.CompanyFolders.GetByIdAsync(folderId);
            if (folder == null) return;

            if (isAdding)
            {
                folder.TotalSizeBytes += sizeBytes;
                folder.FileCount++;
            }
            else
            {
                folder.TotalSizeBytes = Math.Max(0, folder.TotalSizeBytes - sizeBytes);
                folder.FileCount = Math.Max(0, folder.FileCount - 1);
            }

            _unitOfWork.CompanyFolders.Update(folder);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<bool> HasStorageQuotaAsync(int companyId, long additionalBytes)
        {
            var totalStorage = await _unitOfWork.CompanyFolders.GetTotalStorageByCompanyIdAsync(companyId);
            // You can implement company-specific storage limits here
            // For now, just check if adding would exceed a reasonable limit (e.g., 10GB)
            const long maxStorage = 10L * 1024 * 1024 * 1024; // 10GB
            return (totalStorage + additionalBytes) <= maxStorage;
        }

        private IEnumerable<CompanyFolderDto> MapToDtoList(IEnumerable<CompanyFolder> folders)
        {
            return folders.Select(MapToDto).ToList();
        }

        private CompanyFolderDto MapToDto(CompanyFolder folder)
        {
            return new CompanyFolderDto
            {
                Id = folder.Id,
                CompanyId = folder.CompanyId,
                CompanyName = folder.Company?.Name ?? "",
                Name = folder.Name,
                Description = folder.Description,
                FolderPath = folder.FolderPath,
                ParentFolderId = folder.ParentFolderId,
                ParentFolderName = folder.ParentFolder?.Name,
                TotalSizeBytes = folder.TotalSizeBytes,
                FileCount = folder.FileCount,
                TotalSizeFormatted = FormatBytes(folder.TotalSizeBytes),
                IsActive = folder.IsActive,
                MaxSizeBytes = folder.MaxSizeBytes,
                MaxSizeFormatted = folder.MaxSizeBytes.HasValue ? FormatBytes(folder.MaxSizeBytes.Value) : null,
                IsPublic = folder.IsPublic,
                FolderType = folder.FolderType.ToString(),
                CreatedAt = folder.CreatedAt,
                UpdatedAt = folder.UpdatedAt,
                SubFolderCount = folder.SubFolders?.Count() ?? 0
            };
        }

        private static string FormatBytes(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }

    public class CompanyStorageInfoDto
    {
        public int CompanyId { get; set; }
        public long TotalStorageBytes { get; set; }
        public string TotalStorageFormatted { get; set; } = string.Empty;
        public long TotalFileCount { get; set; }
        public int FolderCount { get; set; }
        public IEnumerable<CompanyFolderDto> Folders { get; set; } = new List<CompanyFolderDto>();
    }
}
