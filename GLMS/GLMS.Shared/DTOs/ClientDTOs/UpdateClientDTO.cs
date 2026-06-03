using GLMS.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Shared.DTOs.ClientDTOs
{
    public class UpdateClientDTO
    {
        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public Region Region { get; set; }
    }
}