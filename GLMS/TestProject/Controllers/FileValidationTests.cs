using Microsoft.AspNetCore.Http;
using System.Text;
using GLMS.API.Services;
using GLMS.Tests.Services;
using GLMS.MVC.Services.Http;

namespace GLMS.Tests.Controllers
{
    public class FileValidationTests
    {
        private readonly IFileValidationService _fileService;

        public FileValidationTests()
        {
            _fileService = new FileValidationService();
        }

        private IFormFile CreateMockFile(string fileName, string content = "Hello World")
        {
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

            return new FormFile(stream, 0, stream.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = GetContentType(fileName)
            };
        }

        [Fact]
        public async Task ConvertUsdToZar_CalculatesCorrectly()
        {
            var handler = new FakeHttpMessageHandler();
            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://fakeapi.com/")
            };
            var service = new CurrencyService(httpClient);

            var result = await service.ConvertUsdToZar(10);

            Assert.Equal(180, result);
        }

        private string GetContentType(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLowerInvariant();

            return ext switch
            {
                ".pdf" => "application/pdf",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".doc" => "application/msword",
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                _ => "application/octet-stream"
            };
        }

        [Theory]
        [InlineData("document.pdf")]
        [InlineData("image.png")]
        [InlineData("report.docx")]
        public async Task ValidateFile_ValidExtensions_ReturnsFileName(string fileName)
        {
            var file = CreateMockFile(fileName);

            var result = await _fileService.ValidateAndSaveFileAsync(file, "Uploads");

            Assert.False(string.IsNullOrEmpty(result));
        }

        [Theory]
        [InlineData("malware.exe")]
        [InlineData("script.js")]
        [InlineData("archive.zip")]
        public async Task ValidateFile_InvalidExtensions_Throws(string fileName)
        {
            var file = CreateMockFile(fileName);
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _fileService.ValidateAndSaveFileAsync(file, "Uploads"));
        }
    }
}