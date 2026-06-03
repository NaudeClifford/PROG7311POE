using GLMS.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace GLMS.MVC.ViewModels
{
    public class ServiceRequestViewModel
    {
        public int Id { get; set; }

        public int ContractId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        [Range(0.01, 9999999)]
        public decimal UsdAmount { get; set; }

        public decimal ZarAmount { get; set; }

        [Range(1, 365)]
        public int? DeliveryDays { get; set; }

        public RequestStatus Status { get; set; }

        public string? FilePath { get; set; }

        public IFormFile? File { get; set; }
    }
}