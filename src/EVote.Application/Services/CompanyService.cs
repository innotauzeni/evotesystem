using AutoMapper;
using EVote.Application.DTOs.CompanyDtos;
using EVote.Core.Entities;
using EVote.Core.Interfaces;

namespace EVote.Application.Services
{
    public class CompanyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CompanyService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
        {
            var companies = await _unitOfWork.Companies.GetAllAsync();
            return _mapper.Map<IEnumerable<CompanyDto>>(companies);
        }

        public async Task<CompanyDto?> GetCompanyByIdAsync(int id)
        {
            var company = await _unitOfWork.Companies.GetByIdAsync(id);
            return company == null ? null : _mapper.Map<CompanyDto>(company);
        }

        public async Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto createCompanyDto)
        {
            var company = _mapper.Map<Company>(createCompanyDto);
            await _unitOfWork.Companies.AddAsync(company);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<CompanyDto>(company);
        }

        public async Task<bool> UpdateCompanyAsync(int id, CreateCompanyDto updateCompanyDto)
        {
            var company = await _unitOfWork.Companies.GetByIdAsync(id);
            if (company == null) return false;

            _mapper.Map(updateCompanyDto, company);
            _unitOfWork.Companies.Update(company);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteCompanyAsync(int id)
        {
            var company = await _unitOfWork.Companies.GetByIdAsync(id);
            if (company == null) return false;

            _unitOfWork.Companies.Remove(company);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<Company?> GetCompanyByNameAsync(string name)
        {
            return await _unitOfWork.Companies.GetByNameAsync(name);
        }

        public async Task<IEnumerable<CompanyDto>> GetActiveCompaniesAsync()
        {
            var companies = await _unitOfWork.Companies.GetActiveCompaniesAsync();
            return _mapper.Map<IEnumerable<CompanyDto>>(companies);
        }

        public async Task<bool> UploadLogoAsync(int id, byte[]? logoBytes, string? fileName)
        {
            if (logoBytes == null || logoBytes.Length == 0 || string.IsNullOrEmpty(fileName))
                return false;

            var company = await _unitOfWork.Companies.GetByIdAsync(id);
            if (company == null) return false;

            // Ensure uploads directory exists
            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "logos");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            // Generate unique filename
            var extension = Path.GetExtension(fileName);
            var uniqueFileName = $"company_{id}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
            var filePath = Path.Combine(uploadsPath, uniqueFileName);

            // Save file
            await File.WriteAllBytesAsync(filePath, logoBytes);

            // Update company logo path
            company.LogoUrl = $"/uploads/logos/{uniqueFileName}";
            _unitOfWork.Companies.Update(company);
            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}
