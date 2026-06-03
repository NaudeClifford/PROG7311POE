using GLMS.Shared.Enums;

public class RegisterClientDTO
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public Region Region { get; set; }
    public string? Password { get; set; }
}