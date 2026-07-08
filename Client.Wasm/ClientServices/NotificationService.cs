using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class NotificationService
    {
        private readonly HttpClient _http;
        public NotificationService(HttpClient http) => _http = http;

        public async Task<List<Notification>> GetByUserAsync(int userId) =>
            await _http.GetFromJsonAsync<List<Notification>>($"api/notification/user/{userId}") ?? new();

        public async Task<List<Notification>> GetUnreadAsync(int userId) =>
            await _http.GetFromJsonAsync<List<Notification>>($"api/notification/unread/{userId}") ?? new();

        public async Task<bool> MarkAsReadAsync(int id)
        {
            var response = await _http.PutAsync($"api/notification/{id}/read", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> MarkAllAsReadAsync(int userId)
        {
            var response = await _http.PutAsync($"api/notification/read-all/{userId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            var result = await _http.GetFromJsonAsync<Dictionary<string, int>>($"api/notification/unread-count/{userId}");
            return result?.GetValueOrDefault("count", 0) ?? 0;
        }
    }
}
