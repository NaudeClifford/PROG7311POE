using Microsoft.AspNetCore.Identity;

namespace GLMSAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }

        public int? ClientId { get; set; }
        public Client? Client { get; set; }
    }
}
