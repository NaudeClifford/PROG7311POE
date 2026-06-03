using System.ComponentModel.DataAnnotations;

namespace GLMS.MVC.ViewModels
{
    public class LoginViewModel
    {
        [EmailAddress]
        public string? Email { get; set; }

        public string? Password { get; set; }
    }
}
