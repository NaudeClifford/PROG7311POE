using AutoMapper;
using GLMS.Shared.DTOs.ClientDTOs;
using GLMSAPI.Models;

namespace GLMS.API.Profiles
{
    public class ClientProfile : Profile
    {

        public ClientProfile() { 
        
            //Entity -> DTO
            CreateMap<Client, ClientDTO>();

            CreateMap<Client, ClientProfileDTO>();

            //DTO -> Entity
            CreateMap<CreateClientDTO, Client>();

            //Update DTO -> existing Entity
            CreateMap<UpdateClientDTO, Client>();
        }
    }
}
