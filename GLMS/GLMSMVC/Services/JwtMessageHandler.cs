using GLMS.MVC.Services.TokenService;
using System.Net.Http.Headers;

namespace GLMSMVC.Services.Http
{
    public class JwtMessageHandler : DelegatingHandler
    {
        private readonly ITokenService _tokenService;

        public JwtMessageHandler(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var token = _tokenService.GetToken();
            Console.WriteLine($"JWT: {token}");
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}