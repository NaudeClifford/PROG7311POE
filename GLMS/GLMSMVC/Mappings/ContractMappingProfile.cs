using AutoMapper;
using GLMS.MVC.ViewModels;
using GLMS.Shared.DTOs.ContractDTOs;
using System.Diagnostics.Contracts;

namespace GLMS.MVC.Mappings
{
    public class ContractMappingProfile : Profile
    {
        public ContractMappingProfile()
        {
            //DTO -> ViewModel
            CreateMap<ContractDTO, ContractViewModel>();

            //ViewModel => DTO (Create)
            CreateMap<ContractViewModel, CreateContractDTO>();

            CreateMap<ContractViewModel, UpdateContractDTO>();

            CreateMap<ContractViewModel, UpdateContractStatusDTO>();


        }
    }
}
