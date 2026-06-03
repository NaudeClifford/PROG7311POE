using GLMS.Shared.DTOs.ContractDTOs;
using GLMS.Shared.Enums;

namespace GLMS.Shared.DTOs.ClientDTOs
{
    public class ClientProfileDTO
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        public Region Region { get; set; }

        public string? UserId { get; set; }

        public List<ContractDTO> Contracts { get; set; } = new();
    }
}