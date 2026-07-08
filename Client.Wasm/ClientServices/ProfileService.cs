using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class ProfileService
    {
        private readonly HttpClient _http;
        public ProfileService(HttpClient http) => _http = http;

        public async Task<UserProfile?> GetByUserIdAsync(int userId) =>
            await _http.GetFromJsonAsync<UserProfile?>($"api/profile/{userId}");

        public async Task<UserProfile?> CreateAsync(UserProfile profile)
        {
            var response = await _http.PostAsJsonAsync("api/profile", profile);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<UserProfile>();
        }

        public async Task<UserProfile?> UpdateAsync(int id, UserProfile profile)
        {
            var response = await _http.PutAsJsonAsync($"api/profile/{id}", profile);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<UserProfile>();
        }

        public async Task<bool> UpdateFullNameAsync(int userId, string? fullName, string? phoneNumber)
        {
            var response = await _http.PutAsJsonAsync($"api/profile/user/{userId}/fullname", new { fullName, phoneNumber });
            return response.IsSuccessStatusCode;
        }
    }
}
