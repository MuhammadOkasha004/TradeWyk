using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class ManageUsersService
    {
        private readonly HttpClient _http;
        public ManageUsersService(HttpClient http) => _http = http;

        public async Task<List<User>> GetAllAsync() =>
            await _http.GetFromJsonAsync<List<User>>("api/manageusers") ?? new();

        public async Task<User?> GetByIdAsync(int id) =>
            await _http.GetFromJsonAsync<User>($"api/manageusers/{id}");

        public async Task<bool> SuspendAsync(int id)
        {
            var response = await _http.PutAsync($"api/manageusers/{id}/suspend", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UnsuspendAsync(int id)
        {
            var response = await _http.PutAsync($"api/manageusers/{id}/unsuspend", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id) =>
            (await _http.DeleteAsync($"api/manageusers/{id}")).IsSuccessStatusCode;
    }
}
