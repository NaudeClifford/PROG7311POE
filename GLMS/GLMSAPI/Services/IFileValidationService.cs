namespace GLMS.API.Services
{
    public interface IFileValidationService
    {
        Task<string> ValidateAndSaveFileAsync(IFormFile file, string uploadFolder);
        public void DeleteFile(string? fileName, string uploadFolder);
    }
}
