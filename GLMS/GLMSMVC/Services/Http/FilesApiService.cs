using System.Net.Http.Headers;

public class FilesApiService
{
    private readonly HttpClient _httpClient;

    public FilesApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HttpResponseMessage> ViewFileAsync(string fileName)
    {

        return await _httpClient.GetAsync(
            $"api/files/view/{Uri.EscapeDataString(fileName)}");
    }

    public async Task<HttpResponseMessage> DownloadFileAsync(string fileName)
    {

        return await _httpClient.GetAsync(
            $"api/files/download/{Uri.EscapeDataString(fileName)}");
    }

    public async Task<bool> DeleteFileAsync(string fileName)
    {

        var response = await _httpClient.DeleteAsync(
            $"api/files/{Uri.EscapeDataString(fileName)}");

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ReplaceFileAsync(string fileName, IFormFile file)
    {
        using var content = new MultipartFormDataContent();

        using var fileStream = file.OpenReadStream();
        var streamContent = new StreamContent(fileStream);

        streamContent.Headers.ContentType =
            new MediaTypeHeaderValue(file.ContentType);

        content.Add(streamContent, "file", file.FileName);

        var response = await _httpClient.PostAsync(
            $"api/files/replace/{Uri.EscapeDataString(fileName)}",
            content);

        return response.IsSuccessStatusCode;
    }
}