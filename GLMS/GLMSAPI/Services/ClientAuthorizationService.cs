using GLMSAPI.Models;
using System.Security.Claims;

namespace GLMS.API.Services
{
    public class ClientAuthorizationService : IClientAuthorizationService
    {
        public bool IsAdmin(ClaimsPrincipal user)
        {
            return user.IsInRole("Admin");
        }

        public string GetUserId(ClaimsPrincipal user)
        {
            return user.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        public bool CanAccessServiceRequest(ServiceRequest entity, ClaimsPrincipal user)
        {
            var userId = GetUserId(user);

            if (user.IsInRole("Admin"))
                return true;

            return entity.Contract.Client.UserId == userId;
        }

        public bool CanAccessContract(Contract entity, ClaimsPrincipal user)
        {
            var userId = GetUserId(user);

            if (user.IsInRole("Admin"))
                return true;

            return entity.Client.UserId == userId;
        }
        public bool CanAccessClient(ClaimsPrincipal user, string clientUserId)
        {
            var isAdmin = IsAdmin(user);
            var userId = GetUserId(user);

            return isAdmin || userId == clientUserId;
        }
    }
}
