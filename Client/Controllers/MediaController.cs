using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text;

namespace Tradewyk.Client.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MediaController : ControllerBase
    {
        private readonly IConfiguration _config;
        private static readonly HashSet<string> AllowedTypes = new()
        {
            "image/jpeg", "image/png", "image/gif", "image/webp"
        };

        public MediaController(IConfiguration config)
        {
            _config = config;
        }

        [HttpPost("upload")]
        [Authorize]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            try
            {
                Console.WriteLine($"[MEDIA API] Upload received: name={file?.FileName}, size={file?.Length}, type={file?.ContentType}");

                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "No file was provided." });

                if (!AllowedTypes.Contains(file.ContentType.ToLowerInvariant()))
                    return BadRequest(new { message = "Only image files are allowed." });

                var url = await UploadToCloudinaryAsync(file);
                if (url == null)
                    return StatusCode(502, new { message = "Failed to upload image to Cloudinary." });

                Console.WriteLine($"[MEDIA API] Upload succeeded -> {url}");
                return Ok(new { url });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[MEDIA API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[MEDIA API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[MEDIA API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred while uploading the file.", error = ex.Message });
            }
        }

        [HttpPost("upload-multiple")]
        [Authorize]
        public async Task<IActionResult> UploadMultiple([FromForm] List<IFormFile> files)
        {
            try
            {
                Console.WriteLine($"[MEDIA API] UploadMultiple received: count={files?.Count}");

                if (files == null || files.Count == 0)
                    return BadRequest(new { message = "No files were provided." });

                var urls = new List<string>();
                foreach (var file in files)
                {
                    if (file == null || file.Length == 0) continue;
                    if (!AllowedTypes.Contains(file.ContentType.ToLowerInvariant())) continue;

                    var url = await UploadToCloudinaryAsync(file);
                    if (!string.IsNullOrEmpty(url)) urls.Add(url);
                }

                if (urls.Count == 0)
                    return BadRequest(new { message = "No valid images were uploaded." });

                Console.WriteLine($"[MEDIA API] UploadMultiple succeeded -> {urls.Count} image(s)");
                return Ok(new { urls });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[MEDIA API ERROR] Type={ex.GetType().Name} Message={ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[MEDIA API ERROR] Inner={ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
                Console.Error.WriteLine($"[MEDIA API ERROR] StackTrace={ex.StackTrace}");
                return StatusCode(500, new { message = "An error occurred while uploading the files.", error = ex.Message });
            }
        }

        private async Task<string?> UploadToCloudinaryAsync(IFormFile file)
        {
            var cloudName = _config["Cloudinary:CloudName"];
            var apiKey = _config["Cloudinary:ApiKey"];
            var apiSecret = _config["Cloudinary:ApiSecret"]
                ?? Environment.GetEnvironmentVariable("CLOUDINARY_API_SECRET");

            if (string.IsNullOrEmpty(cloudName) || string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret))
            {
                Console.Error.WriteLine("[MEDIA API] Cloudinary configuration is incomplete.");
                return null;
            }

            try
            {
                using var client = new HttpClient();
                var endpoint = $"https://api.cloudinary.com/v1_1/{cloudName}/image/upload";

                await using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                ms.Position = 0;

                using var content = new MultipartFormDataContent();
                content.Add(new StreamContent(ms), "file", file.FileName);

                var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{apiKey}:{apiSecret}"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);

                var response = await client.PostAsync(endpoint, content);
                if (!response.IsSuccessStatusCode)
                {
                    var err = await response.Content.ReadAsStringAsync();
                    Console.Error.WriteLine($"[MEDIA API] Cloudinary responded {response.StatusCode}: {err}");
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("secure_url", out var url))
                    return url.GetString();

                return null;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[MEDIA API] Cloudinary upload exception: {ex.Message}");
                return null;
            }
        }
    }
}
