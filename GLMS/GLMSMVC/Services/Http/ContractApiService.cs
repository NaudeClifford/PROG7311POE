using GLMS.Shared.DTOs.ClientDTOs;
using GLMS.Shared.DTOs.ContractDTOs;
using GLMS.Shared.DTOs.ServiceRequestDTOs;
using GLMS.Shared.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace GLMS.MVC.Services.Http
{
    public class ContractApiService
    {
        private readonly HttpClient _http;

        public ContractApiService(HttpClient http)
        {
            _http = http;
        }

        // CONTRACTS

        // GET MY CONTRACTS (CLIENT)
        public async Task<List<ContractDTO>?> GetMyContractsAsync()
        {
            var response = await _http.GetAsync("api/contracts/my");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<List<ContractDTO>>();
        }

        // GET CONTRACT BY ID
        public async Task<ContractDTO?> GetByIdAsync(int id)
        {
            var response = await _http.GetAsync($"api/contracts/{id}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<ContractDTO>();
        }

        // GET ALL CONTRACTS (ADMIN FILTER)
        public async Task<List<ContractDTO>?> GetAllAsync(DateTime? fromDate, DateTime? toDate, string? status)
        {
            var query = "api/contracts?";

            if (fromDate.HasValue)
                query += $"startDate={fromDate.Value:O}&";

            if (toDate.HasValue)
                query += $"endDate={toDate.Value:O}&";

            if (!string.IsNullOrEmpty(status))
                query += $"status={status}";

            var response = await _http.GetAsync(query);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<List<ContractDTO>>();
        }

        // CREATE CONTRACT (WITH FILE)
        public async Task<bool> CreateAsync(CreateContractDTO dto, IFormFile? file)
        {
            using var form = new MultipartFormDataContent();

            form.Add(new StringContent(dto.StartDate.ToString("o")), nameof(dto.StartDate));
            form.Add(new StringContent(dto.EndDate.ToString("o")), nameof(dto.EndDate));

            if (!string.IsNullOrWhiteSpace(dto.ServiceLevel))
                form.Add(new StringContent(dto.ServiceLevel), "ServiceLevel");

            if (file != null)
            {
                var stream = file.OpenReadStream();

                var fileContent = new StreamContent(stream);

                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                form.Add(fileContent, "AgreementFile", file.FileName);
            }

            // SERVICE REQUESTS

            if (dto.ServiceRequests != null)
            {
                for (int i = 0; i < dto.ServiceRequests.Count; i++)
                {
                    var sr = dto.ServiceRequests[i];

                    if (string.IsNullOrWhiteSpace(sr.Description))
                        continue;

                    form.Add(new StringContent(sr.Name ?? ""), $"ServiceRequests[{i}].Name");
                    form.Add(new StringContent(sr.Description ?? ""), $"ServiceRequests[{i}].Description");
                    form.Add(new StringContent(sr.UsdAmount.ToString()), $"ServiceRequests[{i}].UsdAmount");
                    form.Add(new StringContent(sr.DeliveryDays?.ToString() ?? ""), $"ServiceRequests[{i}].DeliveryDays");

                    if (sr.File != null)
                    {
                        var srFileContent = new StreamContent(sr.File.OpenReadStream());
                        srFileContent.Headers.ContentType =
                            new MediaTypeHeaderValue(sr.File.ContentType);

                        form.Add(srFileContent,
                            $"ServiceRequests[{i}].File",
                            sr.File.FileName);
                    }
                }
            }

            var response = await _http.PostAsync("api/contracts", form);

            return response.IsSuccessStatusCode;
        
        }

        //update contract
        public async Task<bool> UpdateAsync(int id, UpdateContractDTO dto)
        {
            var response = await _http.PutAsJsonAsync($"api/contracts/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        // DELETE CONTRACT
        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/contracts/{id}");
            return response.IsSuccessStatusCode;
        }

        // SERVICE REQUESTS
        // ADD SERVICE REQUEST (MULTIPART)
        public async Task<bool> AddServiceRequestAsync(int contractId, 
        CreateServiceRequestDTO dto, IFormFile? file)
        {
            using var form = new MultipartFormDataContent();

            form.Add(new StringContent(dto.Name ?? ""), "Name");
            form.Add(new StringContent(dto.Description ?? ""), "Description");
            form.Add(new StringContent(dto.UsdAmount.ToString()), "UsdAmount");
            if (dto.DeliveryDays.HasValue)
                form.Add(new StringContent(dto.DeliveryDays.Value.ToString()), "DeliveryDays");

            if (file != null)
            {
                var stream = file.OpenReadStream();
                var fileContent = new StreamContent(stream);

                fileContent.Headers.ContentType =
                    new MediaTypeHeaderValue(file.ContentType);

                form.Add(fileContent, "file", file.FileName);
            }

            var response = await _http.PostAsync($"api/contracts/{contractId}/service-requests", form);

            return response.IsSuccessStatusCode;
        }

        // ADMIN ACTIONS
        public async Task<bool> UpdateStatusAsync(int contractId, ContractStatus status)
        {

            var response = await _http.PutAsJsonAsync(
                $"api/contracts/{contractId}/status", status);

            return response.IsSuccessStatusCode;
        }

        // CLIENT MANAGEMENT (ADMIN)
        public async Task<List<ClientDTO>?> GetClientsAsync()
        {
            var response = await _http.GetAsync("api/clients");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<List<ClientDTO>>();
        }

        public async Task<ClientDTO?> GetClientByIdAsync(int id)
        {
            var response = await _http.GetAsync($"api/clients/{id}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<ClientDTO>();
        }

        public async Task<List<ContractDTO>> GetByClientIdAsync(int clientId)
        {
            var response = await _http.GetAsync($"api/contracts/client/{clientId}");

            if (!response.IsSuccessStatusCode)
                return new List<ContractDTO>();

            return await response.Content.ReadFromJsonAsync<List<ContractDTO>>()
                   ?? new List<ContractDTO>();
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/clients/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ReplaceContractFileAsync(int id, IFormFile file)
        {
            using var content = new MultipartFormDataContent();

            using var stream = file.OpenReadStream();
            var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(file.ContentType);

            content.Add(fileContent, "file", file.FileName);

            var response = await _http.PostAsync(
                $"api/contracts/{id}/file",
                content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteContractFileAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/contracts/{id}/file");

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ReplaceServiceRequestFileAsync(int id, IFormFile file)
        {
            using var content = new MultipartFormDataContent();

            using var stream = file.OpenReadStream();
            var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(file.ContentType);

            content.Add(fileContent, "file", file.FileName);

            var response = await _http.PostAsync(
                $"api/contracts/service-requests/{id}/file",
                content);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateServiceRequestAsync(int id, CreateServiceRequestDTO dto, IFormFile? file = null)
        {
            using var form = new MultipartFormDataContent();

            form.Add(new StringContent(dto.Description ?? ""), "Description");
            form.Add(new StringContent(dto.UsdAmount.ToString()), "UsdAmount");
            form.Add(new StringContent(dto.DeliveryDays.ToString()), "DeliveryDays");

            if (file != null)
            {
                var stream = file.OpenReadStream();
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                form.Add(fileContent, "file", file.FileName);
            }

            var response = await _http.PutAsync(
                $"api/service-requests/{id}",
                form);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateServiceRequestStatusAsync(int id, RequestStatus status)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/service-requests/{id}/status",
                status);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UploadAgreementAsync(int contractId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            using var content = new MultipartFormDataContent();

            using var stream = file.OpenReadStream();
            var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(file.ContentType);

            content.Add(fileContent, "file", file.FileName);

            var response = await _http.PostAsync(
                $"api/contracts/{contractId}/file",
                content
            );

            return response.IsSuccessStatusCode;
        }

        public async Task<decimal?> ConvertUsdToZarAsync(decimal usd)
        {
            var response = await _http.GetAsync($"api/currency/convert?usd={usd}");

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<ConvertResponse>();

            return result?.ZarAmount;
        }

        public class ConvertResponse
        {
            public decimal ZarAmount { get; set; }
        }

        public async Task<bool> DeleteServiceRequestFileAsync(int id)
        {
            var response = await _http.DeleteAsync(
                $"api/contracts/service-requests/{id}/file");

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteServiceRequestAsync(int requestId)
        {
            var response = await _http.DeleteAsync($"api/contracts/service-requests/{requestId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAllServiceRequestsAsync(int contractId)
        {
            var response = await _http.DeleteAsync($"api/contracts/service-requests/contract/{contractId}");
            return response.IsSuccessStatusCode;
        }
    }
}