using GLMSAPI.Models;
using System.Security.Claims;

namespace GLMS.API.Services
{
    public interface IClientAuthorizationService
    {
        bool IsAdmin(ClaimsPrincipal user);
        string GetUserId(ClaimsPrincipal user);
        bool CanAccessServiceRequest(ServiceRequest entity, ClaimsPrincipal user);
        bool CanAccessContract(Contract entity, ClaimsPrincipal user);
        bool CanAccessClient(ClaimsPrincipal user, string clientUserId);
    }
}
