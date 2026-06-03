using AutoMapper;
using GLMS.Shared.DTOs.ServiceRequestDTOs;
using GLMSAPI.Models;

namespace GLMS.API.Profiles
{
    public class ServiceRequestProfile : Profile
    {
        public ServiceRequestProfile()
        {
            // Entity -> DTO
            CreateMap<ServiceRequest, ServiceRequestDTO>();

            // DTO -> Entity (CREATE)
            CreateMap<CreateServiceRequestDTO, ServiceRequest>()
                .ForMember(dest => dest.Contract, opt => opt.Ignore())
                .ForMember(dest => dest.ContractId, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.UploadedAt, opt => opt.Ignore())
                .ForMember(dest => dest.ZarAmount, opt => opt.Ignore());

        }
    }
}