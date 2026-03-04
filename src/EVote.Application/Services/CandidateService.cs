using AutoMapper;
using EVote.Application.DTOs.CandidateDtos;
using EVote.Core.Entities;
using EVote.Core.Interfaces;

namespace EVote.Application.Services
{
    public class CandidateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CandidateService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CandidateDto>> GetAllCandidatesAsync()
        {
            var candidates = await _unitOfWork.Candidates.GetAllAsync();
            return _mapper.Map<IEnumerable<CandidateDto>>(candidates);
        }

        public async Task<CandidateDto?> GetCandidateByIdAsync(int id)
        {
            var candidate = await _unitOfWork.Candidates.GetByIdAsync(id);
            return candidate == null ? null : _mapper.Map<CandidateDto>(candidate);
        }

        public async Task<IEnumerable<CandidateDto>> GetCandidatesByElectionAsync(int electionId)
        {
            var candidates = await _unitOfWork.Candidates.GetCandidatesByElectionAsync(electionId);
            var candidateDtos = _mapper.Map<IEnumerable<CandidateDto>>(candidates);
            
            var totalVotes = await _unitOfWork.Elections.GetTotalVotesAsync(electionId);
            foreach (var candidate in candidateDtos)
            {
                candidate.Percentage = totalVotes > 0 
                    ? (decimal)candidate.VoteCount / totalVotes * 100 
                    : 0;
            }
            
            return candidateDtos;
        }

        public async Task<CandidateDto> CreateCandidateAsync(CreateCandidateDto createCandidateDto)
        {
            var candidate = _mapper.Map<Candidate>(createCandidateDto);
            await _unitOfWork.Candidates.AddAsync(candidate);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<CandidateDto>(candidate);
        }

        public async Task<bool> UpdateCandidateAsync(int id, CreateCandidateDto updateCandidateDto)
        {
            var candidate = await _unitOfWork.Candidates.GetByIdAsync(id);
            if (candidate == null) return false;

            _mapper.Map(updateCandidateDto, candidate);
            _unitOfWork.Candidates.Update(candidate);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteCandidateAsync(int id)
        {
            var candidate = await _unitOfWork.Candidates.GetByIdAsync(id);
            if (candidate == null) return false;

            _unitOfWork.Candidates.Remove(candidate);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<int> CountByCompanyAsync(int companyId)
        {
            return await _unitOfWork.Candidates.CountByCompanyAsync(companyId);
        }
    }
}
