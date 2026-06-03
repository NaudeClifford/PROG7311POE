using GLMS.Shared.Enums;

namespace GLMS.MVC.ViewModels
{
    public class ContractViewModel
    {
        public int Id { get; set; }
        public string? ClientName { get; set; }
        public ContractStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string? AgreementFilePath { get; set; }

        public IFormFile? AgreementFile { get; set; }
        public string? ServiceLevel { get; set; }

        public List<ServiceRequestViewModel> ServiceRequests { get; set; } = new();
    }
}