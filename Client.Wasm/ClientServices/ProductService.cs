using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class ProductService
    {
        private readonly HttpClient _http;
        public ProductService(HttpClient http) => _http = http;

        public async Task<List<Product>> GetAllAsync() =>
            await _http.GetFromJsonAsync<List<Product>>("api/product") ?? new();

        public async Task<Product?> GetByIdAsync(int id) =>
            await _http.GetFromJsonAsync<Product>($"api/product/{id}");

        public async Task<Product?> AddAsync(Product product)
        {
            var response = await _http.PostAsJsonAsync("api/product", product);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Product>();
            return null;
        }

        public async Task<bool> UpdateAsync(int id, Product product)
        {
            var response = await _http.PutAsJsonAsync($"api/product/{id}", product);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id) =>
            (await _http.DeleteAsync($"api/product/{id}")).IsSuccessStatusCode;

        public async Task<List<Product>> SearchAsync(string? keyword, int? categoryId, decimal? minPrice, decimal? maxPrice)
        {
            var query = $"api/product/search?keyword={keyword}&categoryId={categoryId}&minPrice={minPrice}&maxPrice={maxPrice}";
            return await _http.GetFromJsonAsync<List<Product>>(query) ?? new();
        }

        public async Task<List<Product>> GetBySellerAsync(int sellerId) =>
            await _http.GetFromJsonAsync<List<Product>>($"api/product/seller/{sellerId}") ?? new();

    }
}
