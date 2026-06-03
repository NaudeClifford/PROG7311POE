using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Shared.DTOs.ServiceRequestDTOs
{
    public class CreateServiceRequestDTO
    {
        public string TempId { get; set; } = Guid.NewGuid().ToString();

        public int ContractId { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal UsdAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ZarAmount { get; set; }

        [Range(1, 3650)]
        public int? DeliveryDays { get; set; }

        public IFormFile? File { get; set; }

    }
}