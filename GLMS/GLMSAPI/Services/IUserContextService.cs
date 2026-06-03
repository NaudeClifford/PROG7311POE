namespace GLMS.API.Services
{
    public interface IUserContextService
    {
        string? UserId { get; }
        string? FullName { get; }
        bool IsAuthenticated { get; }
    }
}
