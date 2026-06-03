using AutoMapper;
using GLMS.MVC.ViewModels;
using GLMS.Shared.DTOs.ClientDTOs;

namespace GLMS.MVC.Mapping
{
    public class ClientMappingProfile : Profile
    {
        public ClientMappingProfile()
        {
            CreateMap<ClientDTO, ClientViewModel>();
            CreateMap<ClientProfileDTO, ClientViewModel>();
        }
    }
}