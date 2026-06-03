using System;
using System.Collections.Generic;
using System.Text;
using GLMS.API.Services;
using GLMSAPI.Models;
using System.Security.Claims;

namespace GLMS.Tests.Services
{

    public class FakeClientAuthService : IClientAuthorizationService
    {
        public bool CanAccessClient(ClaimsPrincipal user, string clientUserId)
            => true;

        public bool CanAccessContract(Contract contract, ClaimsPrincipal user)
            => true;

        public bool CanAccessServiceRequest(ServiceRequest request, ClaimsPrincipal user)
            => true;

        public string GetUserId(ClaimsPrincipal user)
            => "test-user-id";

        public bool IsAdmin(ClaimsPrincipal user)
        {
            throw new NotImplementedException();
        }
    }
}
