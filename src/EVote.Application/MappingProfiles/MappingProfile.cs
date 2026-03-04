using AutoMapper;
using EVote.Application.DTOs.CandidateDtos;
using EVote.Application.DTOs.CompanyDtos;
using EVote.Application.DTOs.CompanyFolderDtos;
using EVote.Application.DTOs.ElectionDtos;
using EVote.Application.DTOs.InvoiceDtos;
using EVote.Application.DTOs.QuotationDtos;
using EVote.Application.DTOs.VoteDtos;
using EVote.Core.Entities;

namespace EVote.Application.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Company mappings
            CreateMap<Company, CompanyDto>();
            CreateMap<CreateCompanyDto, Company>();
            CreateMap<Company, CreateCompanyDto>();

            // Election mappings
            CreateMap<Election, ElectionDto>();
            CreateMap<CreateElectionDto, Election>();
            CreateMap<Election, CreateElectionDto>();

            // Candidate mappings
            CreateMap<Candidate, CandidateDto>();
            CreateMap<CreateCandidateDto, Candidate>();
            CreateMap<Candidate, CreateCandidateDto>();

            // Vote mappings
            CreateMap<Vote, VoteDto>()
                .ForMember(dest => dest.CandidateName, 
                    opt => opt.MapFrom(src => src.Candidate.Name));
            CreateMap<CreateVoteDto, Vote>();

            // Invoice mappings
            CreateMap<Invoice, InvoiceDto>();
            CreateMap<InvoiceItem, InvoiceItemDto>();
            CreateMap<InvoicePayment, InvoicePaymentDto>();

            // Quotation mappings
            CreateMap<Quotation, QuotationDto>();
            CreateMap<QuotationItem, QuotationItemDto>();

            // CompanyFolder mappings
            CreateMap<CompanyFolder, CompanyFolderDto>();
            CreateMap<CreateCompanyFolderDto, CompanyFolder>();
        }
    }
}
