using GLMS.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Shared.DTOs.ContractDTOs
{
    public class UpdateContractDTO
    {

        public DateTime EndDate { get; set; }

        public ContractStatus Status { get; set; }

        [StringLength(100)]
        public string? ServiceLevel { get; set; }
    }
}