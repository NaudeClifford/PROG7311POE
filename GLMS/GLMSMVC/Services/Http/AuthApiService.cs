using GLMS.Shared.DTOs.Auth;
using GLMS.Shared.DTOs.ClientDTOs;

namespace GLMS.MVC.Services.Http
{
    public class AuthApiService
    {
        private readonly HttpClient _http;

        public AuthApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<AuthResponseDTO?> LoginAsync(string email, string password)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", new
            {
                Email = email,
                Password = password
            });

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<AuthResponseDTO>();
        }

        public async Task<bool> RegisterClientAsync(CreateClientDTO dto, string password)
        {
            var response = await _http.PostAsJsonAsync("api/clients/register", new
            {
                dto.Name,
                dto.Email,
                dto.PhoneNumber,
                dto.Region,
                Password = password
            });

            return response.IsSuccessStatusCode;
        }
    }
}