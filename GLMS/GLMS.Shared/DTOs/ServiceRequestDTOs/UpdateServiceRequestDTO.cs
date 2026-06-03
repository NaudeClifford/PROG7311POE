using GLMS.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Shared.DTOs.ServiceRequestDTOs
{
    public class UpdateServiceRequestDTO
    {
        public int ContractId { get; set; }

        [StringLength(100)]
        public string? Name { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal UsdAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ZarAmount { get; set; }

        [Range(1, 3650)]
        public int DeliveryDays { get; set; }

        public RequestStatus Status { get; set; }

        public string? FilePath { get; set; }

        public string? FileName { get; set; }
    }
}