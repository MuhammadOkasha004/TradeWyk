using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class ReviewService
    {
        private readonly HttpClient _http;
        public ReviewService(HttpClient http) => _http = http;

        public async Task<List<Review>> GetAllAsync() =>
            await _http.GetFromJsonAsync<List<Review>>("api/review") ?? new();

        public async Task<Review?> GetByIdAsync(int id) =>
            await _http.GetFromJsonAsync<Review>($"api/review/{id}");

        public async Task<bool> AddAsync(Review review)
        {
            var response = await _http.PostAsJsonAsync("api/review", review);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Review>> GetByUserAsync(int userId) =>
            await _http.GetFromJsonAsync<List<Review>>($"api/review/user/{userId}") ?? new();

        public async Task<double> GetAverageRatingAsync(int userId)
        {
            var result = await _http.GetFromJsonAsync<Dictionary<string, double>>($"api/review/average/{userId}");
            return result?.GetValueOrDefault("averageRating", 0) ?? 0;
        }
    }
}
