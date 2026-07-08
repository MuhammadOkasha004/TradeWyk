using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class ProductCategoryService
    {
        private readonly HttpClient _http;
        public ProductCategoryService(HttpClient http) => _http = http;

        public async Task<List<ProductCategory>> GetAllAsync() =>
            await _http.GetFromJsonAsync<List<ProductCategory>>("api/productcategory") ?? new();

        public async Task<ProductCategory?> GetByIdAsync(int id) =>
            await _http.GetFromJsonAsync<ProductCategory>($"api/productcategory/{id}");

        public async Task<bool> AddAsync(ProductCategory category)
        {
            var response = await _http.PostAsJsonAsync("api/productcategory", category);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(int id, ProductCategory category)
        {
            var response = await _http.PutAsJsonAsync($"api/productcategory/{id}", category);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id) =>
            (await _http.DeleteAsync($"api/productcategory/{id}")).IsSuccessStatusCode;
    }
}
