using GLMS.Shared.DTOs.ContractDTOs;
using GLMS.Shared.Enums;

public class AdminApiService
{
    private readonly HttpClient _http;

    public AdminApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<bool> ApproveContract(int id)
    {
        var res = await _http.PutAsJsonAsync(
            $"api/contracts/{id}/status",
            new UpdateContractStatusDTO { Status = ContractStatus.Active });

        return res.IsSuccessStatusCode;
    }

    public async Task<bool> HoldContract(int id)
    {
        var res = await _http.PutAsJsonAsync(
            $"api/contracts/{id}/status",
            new UpdateContractStatusDTO { Status = ContractStatus.OnHold });

        return res.IsSuccessStatusCode;
    }

    public async Task<bool> RejectContract(int id)
    {
        var res = await _http.PutAsJsonAsync(
            $"api/contracts/{id}/status",
            new UpdateContractStatusDTO { Status = ContractStatus.Expired });

        return res.IsSuccessStatusCode;
    }
}