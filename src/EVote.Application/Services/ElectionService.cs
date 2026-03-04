using AutoMapper;
using EVote.Application.DTOs.ElectionDtos;
using EVote.Core.Entities;
using EVote.Core.Interfaces;

namespace EVote.Application.Services
{
    public class ElectionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ElectionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ElectionDto>> GetAllElectionsAsync()
        {
            var elections = await _unitOfWork.Elections.GetAllAsync();
            var electionDtos = _mapper.Map<IEnumerable<ElectionDto>>(elections);
            
            foreach (var election in electionDtos)
            {
                election.TotalVotes = await _unitOfWork.Elections.GetTotalVotesAsync(election.Id);
            }
            
            return electionDtos;
        }

        public async Task<ElectionDto?> GetElectionByIdAsync(int id)
        {
            var election = await _unitOfWork.Elections.GetByIdAsync(id);
            if (election == null) return null;

            var electionDto = _mapper.Map<ElectionDto>(election);
            electionDto.TotalVotes = await _unitOfWork.Elections.GetTotalVotesAsync(id);
            return electionDto;
        }

        public async Task<ElectionDto?> GetElectionWithCandidatesAsync(int id)
        {
            var election = await _unitOfWork.Elections.GetElectionWithCandidatesAsync(id);
            if (election == null) return null;

            return _mapper.Map<ElectionDto>(election);
        }

        public async Task<ElectionDto> CreateElectionAsync(CreateElectionDto createElectionDto)
        {
            var election = _mapper.Map<Election>(createElectionDto);
            await _unitOfWork.Elections.AddAsync(election);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<ElectionDto>(election);
        }

        public async Task<bool> UpdateElectionAsync(int id, CreateElectionDto updateElectionDto)
        {
            var election = await _unitOfWork.Elections.GetByIdAsync(id);
            if (election == null) return false;

            _mapper.Map(updateElectionDto, election);
            _unitOfWork.Elections.Update(election);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteElectionAsync(int id)
        {
            var election = await _unitOfWork.Elections.GetByIdAsync(id);
            if (election == null) return false;

            _unitOfWork.Elections.Remove(election);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> PublishElectionAsync(int id)
        {
            var election = await _unitOfWork.Elections.GetByIdAsync(id);
            if (election == null) return false;

            election.IsPublished = true;
            _unitOfWork.Elections.Update(election);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> CloseElectionAsync(int id)
        {
            var election = await _unitOfWork.Elections.GetByIdAsync(id);
            if (election == null) return false;

            election.IsActive = false;
            _unitOfWork.Elections.Update(election);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<ElectionDto>> GetActiveElectionsByCompanyAsync(int companyId)
        {
            var elections = await _unitOfWork.Elections.GetActiveElectionsByCompanyAsync(companyId);
            return _mapper.Map<IEnumerable<ElectionDto>>(elections);
        }

        public async Task<IEnumerable<ElectionDto>> GetPublishedElectionsByCompanyAsync(int companyId)
        {
            var elections = await _unitOfWork.Elections.GetPublishedElectionsByCompanyAsync(companyId);
            return _mapper.Map<IEnumerable<ElectionDto>>(elections);
        }

        public async Task<IEnumerable<ElectionDto>> GetElectionsByCompanyAsync(int companyId)
        {
            var elections = await _unitOfWork.Elections.GetElectionsByCompanyAsync(companyId);
            return _mapper.Map<IEnumerable<ElectionDto>>(elections);
        }
    }
}
