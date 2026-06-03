using GLMS.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace GLMS.MVC.ViewModels
{
    public class ClientViewModel
    {

        public int Id { get; set; }

        [MaxLength(150)]
        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone, MaxLength(15)]
        public string? PhoneNumber { get; set; }

        public Region Region { get; set; } = Region.Unknown;

        public int ContractsCount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<ContractViewModel> contracts { get; set; } = new();
    }
}
