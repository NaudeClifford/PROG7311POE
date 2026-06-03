using GLMS.Shared.DTOs.ClientDTOs;
using AutoMapper;

namespace GLMS.MVC.Services.Http
{
    public class ClientApiService
    {
        private readonly HttpClient _http;

        public ClientApiService(HttpClient http)
        {
            _http = http;
        }

        //Client
        public async Task<ClientProfileDTO?> GetMyProfileAsync()
        {
            return await _http.GetFromJsonAsync<ClientProfileDTO>(
                "api/clients/profile");
        }

        //Admin
        public async Task<List<ClientDTO>?> GetClientsAsync()
        {
            return await _http.GetFromJsonAsync<List<ClientDTO>>(
                "api/clients");
        }

        public async Task<ClientDTO?> GetClientByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<ClientDTO>(
                $"api/clients/{id}");
        }

        public async Task<bool> UpdateClientAsync(int id, UpdateClientDTO dto)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/clients/{id}", dto);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/clients/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}