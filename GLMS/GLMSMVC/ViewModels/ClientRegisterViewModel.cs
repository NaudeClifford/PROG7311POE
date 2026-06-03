using GLMS.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace GLMS.MVC.ViewModels
{
    public class ClientRegisterViewModel
    {

        [MaxLength(150)]
        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone, MaxLength(15)]
        public string? PhoneNumber { get; set; }

        public Region Region { get; set; } = Region.Unknown;

        [Required, DataType(DataType.Password)]
        public string? Password { get; set; }

        [DataType(DataType.Password), Compare("Password")]
        public string? ConfirmPassword { get; set; }


    }
}
