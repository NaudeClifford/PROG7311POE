using GLMS.Shared.Enums;

namespace GLMS.MVC.ViewModels
{
    public class EditClientViewModel
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public Region Region { get; set; }
    }
}
