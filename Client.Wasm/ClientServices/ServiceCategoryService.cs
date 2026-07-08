using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class ServiceCategoryService
    {
        private readonly HttpClient _http;
        public ServiceCategoryService(HttpClient http) => _http = http;

        public async Task<List<ServiceCategory>> GetAllAsync() =>
            await _http.GetFromJsonAsync<List<ServiceCategory>>("api/servicecategory") ?? new();

        public async Task<ServiceCategory?> GetByIdAsync(int id) =>
            await _http.GetFromJsonAsync<ServiceCategory>($"api/servicecategory/{id}");

        public async Task<bool> AddAsync(ServiceCategory category)
        {
            var response = await _http.PostAsJsonAsync("api/servicecategory", category);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(int id, ServiceCategory category)
        {
            var response = await _http.PutAsJsonAsync($"api/servicecategory/{id}", category);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id) =>
            (await _http.DeleteAsync($"api/servicecategory/{id}")).IsSuccessStatusCode;
    }
}
