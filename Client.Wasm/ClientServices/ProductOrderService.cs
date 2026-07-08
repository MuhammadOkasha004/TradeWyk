using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class ProductOrderService
    {
        private readonly HttpClient _http;
        public ProductOrderService(HttpClient http) => _http = http;

        public async Task<ProductOrder?> AddAsync(ProductOrder order)
        {
            var response = await _http.PostAsJsonAsync("api/productorder", order);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<ProductOrder>();
            return null;
        }

        public async Task<List<ProductOrder>> GetMyOrdersAsync(int buyerId) =>
            await _http.GetFromJsonAsync<List<ProductOrder>>($"api/productorder/my?buyerId={buyerId}") ?? new();

        public async Task<List<ProductOrder>> GetSalesAsync(int sellerId) =>
            await _http.GetFromJsonAsync<List<ProductOrder>>($"api/productorder/sales?sellerId={sellerId}") ?? new();

        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            var response = await _http.PutAsJsonAsync($"api/productorder/{id}/status", new { status });
            return response.IsSuccessStatusCode;
        }
    }
}
