using AutoMapper;
using EVote.Application.DTOs.CandidateDtos;
using EVote.Application.DTOs.VoteDtos;
using EVote.Core.Entities;
using EVote.Core.Interfaces;

namespace EVote.Application.Services
{
    public class VoteService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public VoteService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<VoteDto> CastVoteAsync(CreateVoteDto createVoteDto)
        {
            // Check if user has already voted in this election
            if (await _unitOfWork.Votes.HasUserVotedAsync(createVoteDto.ElectionId, createVoteDto.UserId))
            {
                throw new InvalidOperationException("User has already voted in this election");
            }

            // Check if election is active and published
            var election = await _unitOfWork.Elections.GetByIdAsync(createVoteDto.ElectionId);
            if (election == null || !election.IsActive || !election.IsPublished)
            {
                throw new InvalidOperationException("Election is not available for voting");
            }

            // Check if election is within voting period
            var now = DateTime.UtcNow;
            if (now < election.StartDate || now > election.EndDate)
            {
                throw new InvalidOperationException("Election is not currently accepting votes");
            }

            // Check if candidate exists in this election
            var candidate = await _unitOfWork.Candidates.GetByIdAsync(createVoteDto.CandidateId);
            if (candidate == null || candidate.ElectionId != createVoteDto.ElectionId)
            {
                throw new InvalidOperationException("Invalid candidate for this election");
            }

            // Create vote
            var vote = _mapper.Map<Vote>(createVoteDto);
            vote.VotedAt = DateTime.UtcNow;
            
            await _unitOfWork.Votes.AddAsync(vote);
            
            // Update candidate vote count
            candidate.VoteCount++;
            _unitOfWork.Candidates.Update(candidate);
            
            await _unitOfWork.CompleteAsync();
            
            return _mapper.Map<VoteDto>(vote);
        }

        public async Task<IEnumerable<VoteDto>> GetVotesByElectionAsync(int electionId)
        {
            var votes = await _unitOfWork.Votes.GetVotesByElectionAsync(electionId);
            return _mapper.Map<IEnumerable<VoteDto>>(votes);
        }

        public async Task<bool> HasUserVotedAsync(int electionId, string userId)
        {
            return await _unitOfWork.Votes.HasUserVotedAsync(electionId, userId);
        }

        public async Task<IEnumerable<CandidateDto>> GetElectionResultsAsync(int electionId)
        {
            var candidates = await _unitOfWork.Votes.GetElectionResultsAsync(electionId);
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

        public async Task<CandidateDto?> GetWinnerAsync(int electionId)
        {
            var candidates = await _unitOfWork.Votes.GetElectionResultsAsync(electionId);
            var winner = candidates.OrderByDescending(c => c.VoteCount).FirstOrDefault();
            
            if (winner == null) return null;
            
            var totalVotes = await _unitOfWork.Elections.GetTotalVotesAsync(electionId);
            var winnerDto = _mapper.Map<CandidateDto>(winner);
            winnerDto.Percentage = totalVotes > 0 
                ? (decimal)winnerDto.VoteCount / totalVotes * 100 
                : 0;
            
            return winnerDto;
        }

        public async Task<int> GetTotalVotesAsync(int electionId)
        {
            return await _unitOfWork.Elections.GetTotalVotesAsync(electionId);
        }
    }
}
