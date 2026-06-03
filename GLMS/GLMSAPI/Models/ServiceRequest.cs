using GLMS.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace GLMSAPI.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        [MaxLength(150)]
        public string? Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public decimal UsdAmount { get; set; }
        public decimal ZarAmount { get; set; }

        [Range(1, 365)]
        public int DeliveryDays { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Draft;

        public int ContractId { get; set; }

        public Contract? Contract { get; set; }

        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public DateTime? UploadedAt { get; set; }
    }
}