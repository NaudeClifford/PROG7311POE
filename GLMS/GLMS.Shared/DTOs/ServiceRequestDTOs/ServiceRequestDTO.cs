using GLMS.Shared.Enums;
using Microsoft.AspNetCore.Http;

namespace GLMS.Shared.DTOs.ServiceRequestDTOs
{
    public class ServiceRequestDTO
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public decimal UsdAmount { get; set; }
        public decimal ZarAmount { get; set; }

        public int DeliveryDays { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Draft;

        public int ContractId { get; set; }

        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}