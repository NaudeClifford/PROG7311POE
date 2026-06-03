using AutoMapper;
using GLMS.Shared.DTOs.ContractDTOs;
using GLMSAPI.Models;

namespace GLMS.API.Profiles
{
    public class ContractProfile : Profile
    {
        public ContractProfile()
        {
            // Entity -> DTO
            CreateMap<Contract, ContractDTO>()
                .ForMember(dest => dest.ServiceRequests,
                    opt => opt.MapFrom(src => src.ServiceRequests))
                        .ForMember(dest => dest.AgreementFilePath,
        opt => opt.MapFrom(src => src.AgreementFilePath));

            // DTO -> Entity (create)
            CreateMap<CreateContractDTO, Contract>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Client, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore())
                    .ForMember(dest => dest.ServiceRequests, opt => opt.Ignore());

            // DTO -> Entity (UPDATE)
            CreateMap<UpdateContractDTO, Contract>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Client, opt => opt.Ignore())
                .ForMember(dest => dest.DateCreated, opt => opt.Ignore());

            CreateMap<UpdateContractStatusDTO, Contract>();

        }
    }
}