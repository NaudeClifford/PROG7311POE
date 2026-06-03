using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public FilesController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        // GET: api/files/view/myfile.pdf
        [HttpGet("view/{fileName}")]
        public IActionResult ViewFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest("File name is required.");

            fileName = Path.GetFileName(fileName);

            var uploadsPath = Path.Combine(
                _environment.ContentRootPath,
                "Uploads");

            var fullPath = Path.Combine(uploadsPath, fileName);

            if (!System.IO.File.Exists(fullPath))
                return NotFound("File not found.");

            var contentType = GetContentType(fullPath);

            return PhysicalFile(fullPath, contentType);
        }

        // GET: api/files/download/myfile.pdf
        [HttpGet("download/{fileName}")]
        public IActionResult DownloadFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest("File name is required.");

            fileName = Path.GetFileName(fileName);

            var uploadsPath = Path.Combine(
                _environment.ContentRootPath,
                "Uploads");

            var fullPath = Path.Combine(uploadsPath, fileName);

            if (!System.IO.File.Exists(fullPath))
                return NotFound("File not found.");

            return PhysicalFile(
                fullPath,
                "application/octet-stream",
                fileName);
        }

        // DELETE: api/files/myfile.pdf
        [HttpDelete("{fileName}")]
        public IActionResult DeleteFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest("File name is required.");

            fileName = Path.GetFileName(fileName);

            var uploadsPath = Path.Combine(
                _environment.ContentRootPath,
                "Uploads");

            var fullPath = Path.Combine(uploadsPath, fileName);

            if (!System.IO.File.Exists(fullPath))
                return NotFound("File not found.");

            System.IO.File.Delete(fullPath);

            return Ok(new
            {
                Message = "File deleted successfully."
            });
        }

        // POST: api/files/replace/{fileName}
        [HttpPost("replace/{fileName}")]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> ReplaceFile(string fileName, IFormFile file)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest("File name is required.");

            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            fileName = Path.GetFileName(fileName);

            var uploadsPath = Path.Combine(
                _environment.ContentRootPath,
                "Uploads");

            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var fullPath = Path.Combine(uploadsPath, fileName);

            // delete old file if exists
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            // save new file
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new
            {
                message = "File replaced successfully",
                fileName
            });
        }

        private string GetContentType(string path)
        {
            var extension = Path
                .GetExtension(path)
                .ToLowerInvariant();

            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".pdf" => "application/pdf",
                ".txt" => "text/plain",
                ".doc" => "application/msword",
                ".docx" =>
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" =>
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream"
            };
        }
    }
}