using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class FavoriteService
    {
        private readonly HttpClient _http;
        public FavoriteService(HttpClient http) => _http = http;

        public async Task<List<Favorite>> GetByUserAsync(int userId) =>
            await _http.GetFromJsonAsync<List<Favorite>>($"api/favorite/user/{userId}") ?? new();

        public async Task<bool> AddAsync(Favorite favorite)
        {
            var response = await _http.PostAsJsonAsync("api/favorite", favorite);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RemoveAsync(int id) =>
            (await _http.DeleteAsync($"api/favorite/{id}")).IsSuccessStatusCode;

        public async Task<bool> CheckAsync(int userId, int? productId, int? serviceId)
        {
            var result = await _http.GetFromJsonAsync<Dictionary<string, bool>>($"api/favorite/check?userId={userId}&productId={productId}&providerServiceId={serviceId}");
            return result?.GetValueOrDefault("isFavorited", false) ?? false;
        }
    }
}
