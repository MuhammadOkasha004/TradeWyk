using System.Net.Http.Json;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class AdminDashboardService
    {
        private readonly HttpClient _http;
        public AdminDashboardService(HttpClient http) => _http = http;

        public async Task<Dictionary<string, int>> GetStatsAsync() =>
            await _http.GetFromJsonAsync<Dictionary<string, int>>("api/admindashboard/stats") ?? new();
    }
}
