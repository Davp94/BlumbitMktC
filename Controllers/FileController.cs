using BlumbitMktC.Configs;
using BlumbitMktC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BlumbitMktC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController(IFileStorageService fileStorage, 
    IOptions<S3Options> options) : ControllerBase
    {

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file)
        {
            var stored = await fileStorage.UploadAsync(
                file.OpenReadStream(),
                file.Length,
                file.FileName,
                file.ContentType ?? "application/octet-stream"
            );
            return CreatedAtAction(nameof(Download), new { key = stored.key }, stored);
        }

        [HttpGet("{key}/metadata")]
        public async Task<IActionResult> GetMetadata(string key)
        {
            var metaData = await fileStorage.GetMetadataAsync(key);
            return Ok(metaData);
        }

        [HttpDelete("{key}")]
        public async Task<IActionResult> Delete(string key)
        {
            await fileStorage.DeleteAsync(key);
            return NoContent();
        }

        [HttpGet("{key}")]
        public async Task<IActionResult> Download(string key)
        {
            var file = await fileStorage.DownloadAsync(key);

            HttpContext.Response.RegisterForDispose(file);
            return File(file.Content, file.ContentType, file.FileName);
        }

    }
}
