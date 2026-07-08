using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class ProviderServiceService
    {
        private readonly HttpClient _http;
        public ProviderServiceService(HttpClient http) => _http = http;

        public async Task<List<ProviderService>> GetAllAsync() =>
            await _http.GetFromJsonAsync<List<ProviderService>>("api/providerservice") ?? new();

        public async Task<ProviderService?> GetByIdAsync(int id) =>
            await _http.GetFromJsonAsync<ProviderService>($"api/providerservice/{id}");

        public async Task<ProviderService?> AddAsync(ProviderService ps)
        {
            var response = await _http.PostAsJsonAsync("api/providerservice", ps);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<ProviderService>();
            return null;
        }

        public async Task<bool> UpdateAsync(int id, ProviderService ps)
        {
            var response = await _http.PutAsJsonAsync($"api/providerservice/{id}", ps);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id) =>
            (await _http.DeleteAsync($"api/providerservice/{id}")).IsSuccessStatusCode;

        public async Task<List<ProviderService>> SearchAsync(string? keyword, int? categoryId, decimal? minPrice, decimal? maxPrice)
        {
            var query = $"api/providerservice/search?keyword={keyword}&categoryId={categoryId}&minPrice={minPrice}&maxPrice={maxPrice}";
            return await _http.GetFromJsonAsync<List<ProviderService>>(query) ?? new();
        }

        public async Task<List<ProviderService>> GetByProviderAsync(int providerId) =>
            await _http.GetFromJsonAsync<List<ProviderService>>($"api/providerservice/provider/{providerId}") ?? new();

        public async Task<List<ProviderService>> GetAvailableAsync() =>
            await _http.GetFromJsonAsync<List<ProviderService>>("api/providerservice/available") ?? new();

    }
}
