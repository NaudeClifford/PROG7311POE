using AutoMapper;
using GLMS.MVC.ViewModels;
using GLMS.Shared.DTOs.ServiceRequestDTOs;

namespace GLMS.MVC.Mapping
{
    public class ServiceRequestMappingProfile : Profile
    {
        public ServiceRequestMappingProfile()
        {
            CreateMap<ServiceRequestDTO, ServiceRequestViewModel>();

            CreateMap<ServiceRequestViewModel, CreateServiceRequestDTO>();
        }
    }
}