using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class MediaService
    {
        private readonly HttpClient _http;
        public MediaService(HttpClient http) => _http = http;

        public async Task<string?> UploadProfilePictureAsync(IBrowserFile file, long maxSizeBytes = 5 * 1024 * 1024)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                var stream = file.OpenReadStream(maxSizeBytes);
                var streamContent = new StreamContent(stream);
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
                content.Add(streamContent, "file", file.Name);

                var response = await _http.PostAsync("api/media/upload", content);
                if (!response.IsSuccessStatusCode) return null;

                var result = await response.Content.ReadFromJsonAsync<UploadResult>();
                return result?.Url;
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<string>> UploadMultipleAsync(IReadOnlyList<IBrowserFile> files, long maxSizeBytes = 5 * 1024 * 1024)
        {
            var urls = new List<string>();
            if (files == null || files.Count == 0) return urls;

            try
            {
                using var content = new MultipartFormDataContent();
                foreach (var file in files)
                {
                    var stream = file.OpenReadStream(maxSizeBytes);
                    var streamContent = new StreamContent(stream);
                    streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
                    content.Add(streamContent, "files", file.Name);
                }

                var response = await _http.PostAsync("api/media/upload-multiple", content);
                if (!response.IsSuccessStatusCode) return urls;

                var result = await response.Content.ReadFromJsonAsync<UploadMultipleResult>();
                if (result?.Urls != null) urls.AddRange(result.Urls);
            }
            catch
            {
                // swallow — caller shows its own message
            }
            return urls;
        }

        private class UploadResult
        {
            public string? Url { get; set; }
        }

        private class UploadMultipleResult
        {
            public List<string>? Urls { get; set; }
        }
    }
}
