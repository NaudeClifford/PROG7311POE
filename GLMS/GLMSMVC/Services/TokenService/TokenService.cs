namespace GLMS.MVC.Services.TokenService
{
    public class TokenService : ITokenService
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public TokenService(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public string? GetToken()
        {
            return _contextAccessor.HttpContext?
               .User?
                .FindFirst("JWT")?
                .Value;
        }
    }
}
