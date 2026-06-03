namespace GLMS.API.Services
{
    public class FileValidationService : IFileValidationService
    {
        private readonly string[] _allowedExtensions = { ".pdf", ".doc", ".docx", ".png", ".jpg" };
        private const long _maxFileSize = 5 * 1024 * 1024;

    public async Task<string> ValidateAndSaveFileAsync(IFormFile file, string uploadFolder)
        {
            if (file == null || file.Length == 0)
                throw new InvalidOperationException("File is empty");

            if (file.Length > _maxFileSize)
                throw new InvalidOperationException("File too large");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(extension))
                throw new InvalidOperationException("Invalid file type");

            //MIME check
            if (!file.ContentType.StartsWith("image/") && file.ContentType != "application/pdf" &&
                file.ContentType != "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
                throw new InvalidOperationException("Invalid file content");

            Directory.CreateDirectory(uploadFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            return fileName;
        }

        public void DeleteFile(string? fileName, string uploadFolder)
        {
            if (string.IsNullOrEmpty(fileName))
                return;

            var filePath = Path.Combine(uploadFolder, fileName);

            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}
