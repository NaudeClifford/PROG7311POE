using System.ComponentModel.DataAnnotations;
using GLMS.Shared.Enums;

namespace GLMSAPI.Models
{
    public class Client
    {
        public int Id { get; set; }

        [MaxLength(150)]
        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone, MaxLength(15)]
        public string? PhoneNumber { get; set; }

        public Region Region { get; set; } = Region.Unknown;

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<Contract> Contracts { get; set; } = new();

    }
}
