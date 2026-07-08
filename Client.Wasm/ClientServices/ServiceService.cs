using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class ServiceService
    {
        private readonly HttpClient _http;
        public ServiceService(HttpClient http) => _http = http;

        public async Task<List<Service>> GetAllAsync() =>
            await _http.GetFromJsonAsync<List<Service>>("api/service") ?? new();

        public async Task<Service?> GetByIdAsync(int id) =>
            await _http.GetFromJsonAsync<Service>($"api/service/{id}");

        public async Task<bool> AddAsync(Service service)
        {
            var response = await _http.PostAsJsonAsync("api/service", service);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAsync(int id, Service service)
        {
            var response = await _http.PutAsJsonAsync($"api/service/{id}", service);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id) =>
            (await _http.DeleteAsync($"api/service/{id}")).IsSuccessStatusCode;
    }
}
