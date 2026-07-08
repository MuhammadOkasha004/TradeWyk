using System.Net.Http.Json;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class SellerDashboardStats
    {
        public int TotalProducts { get; set; }
        public int TotalServices { get; set; }
        public int PendingBookings { get; set; }
    }

    public class SellerDashboardService
    {
        private readonly HttpClient _http;
        public SellerDashboardService(HttpClient http) => _http = http;

        public async Task<SellerDashboardStats> GetStatsAsync(int sellerId)
        {
            var dict = await _http.GetFromJsonAsync<Dictionary<string, int>>($"api/sellerdashboard/stats/{sellerId}");
            return new SellerDashboardStats
            {
                TotalProducts = dict?.GetValueOrDefault("totalProducts", 0) ?? 0,
                TotalServices = dict?.GetValueOrDefault("totalServices", 0) ?? 0,
                PendingBookings = dict?.GetValueOrDefault("pendingBookings", 0) ?? 0,
            };
        }
    }
}
