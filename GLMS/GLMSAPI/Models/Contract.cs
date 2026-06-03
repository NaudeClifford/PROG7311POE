using System.ComponentModel.DataAnnotations;
using GLMS.Shared.Enums;

namespace GLMSAPI.Models
{
    public class Contract
    {
        public int Id { get; set; }

        [Required]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Required]
        public DateTime EndDate { get; set; } = DateTime.Now;

        [Required]
        public ContractStatus Status { get; set; }

        public string? ServiceLevel { get; set; }

        public string? AgreementFilePath { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.Now;

        public int ClientId { get; set; }

        public Client? Client { get; set; }

        public List<ServiceRequest> ServiceRequests { get; set; } = new();
    }
}