using System;
using GLMS.Shared.DTOs.ServiceRequestDTOs;
using GLMS.Shared.Enums;

namespace GLMS.Shared.DTOs.ContractDTOs
{
    public class ContractDTO
    {
        public int Id { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public ContractStatus Status { get; set; }

        public string? ServiceLevel { get; set; }

        public DateTime DateCreated { get; set; }

        public int? ClientId { get; set; }

        public string? ClientName { get; set; }
        public string? AgreementFilePath { get; set; }
        public List<ServiceRequestDTO>? ServiceRequests { get; set; } = new();
    }
}