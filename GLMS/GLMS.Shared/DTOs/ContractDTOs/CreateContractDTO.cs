using GLMS.Shared.DTOs.ServiceRequestDTOs;
using GLMS.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Shared.DTOs.ContractDTOs
{
    public class CreateContractDTO
    {

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string? ServiceLevel { get; set; }


        public List<CreateServiceRequestDTO>? ServiceRequests { get; set; }

    }
}