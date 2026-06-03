using GLMS.Shared.DTOs.ServiceRequestDTOs;

namespace GLMS.MVC.Services.Http
{
    public class ServiceRequestApiService
    {
        private readonly HttpClient _http;

        public ServiceRequestApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<ServiceRequestDTO?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<ServiceRequestDTO>(
                $"api/service-requests/{id}");
        }

        public async Task<(bool Success, string? Error)> UpdateServiceRequestDTOAsync(int id, UpdateServiceRequestDTO dto)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/service-requests/{id}", dto);

            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, await response.Content.ReadAsStringAsync());
        }

        public async Task<(bool Success, string? Error)> DeleteServiceRequestDTOAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/service-requests/{id}");

            if (response.IsSuccessStatusCode)
                return (true, null);
            
            return (false, await response.Content.ReadAsStringAsync());
        }
    }
}