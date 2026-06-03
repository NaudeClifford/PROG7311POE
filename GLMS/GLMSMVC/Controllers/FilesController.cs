using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.MVC.Controllers
{
    [Authorize]
    public class FilesController : Controller
    {
        private readonly FilesApiService _filesApiService;

        public FilesController(FilesApiService filesApiService)
        {
            _filesApiService = filesApiService;
        }

        public async Task<IActionResult> ViewFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest();

            var response =
                await _filesApiService.ViewFileAsync(fileName);

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var stream =
                await response.Content.ReadAsStreamAsync();

            var contentType =
                response.Content.Headers.ContentType?.ToString()
                ?? "application/octet-stream";

            return File(stream, contentType);
        }

        public async Task<IActionResult> DownloadFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest();

            var response =
                await _filesApiService.DownloadFileAsync(fileName);

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var stream =
                await response.Content.ReadAsStreamAsync();

            return File(
                stream,
                "application/octet-stream",
                fileName);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteFile(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return BadRequest();

            var deleted =
                await _filesApiService.DeleteFileAsync(fileName);

            if (!deleted)
                return NotFound();

            TempData["Success"] =
                "File deleted successfully.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ReplaceFile(string fileName, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest();

            var result = await _filesApiService.ReplaceFileAsync(fileName, file);

            if (!result)
                return BadRequest();

            TempData["Success"] = "File replaced successfully.";

            return RedirectToAction("Index");
        }
    }
}