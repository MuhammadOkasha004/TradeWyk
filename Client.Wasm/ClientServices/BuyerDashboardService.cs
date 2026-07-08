using System.Net.Http.Json;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class BuyerDashboardStats
    {
        public int TotalBookings { get; set; }
        public int TotalOrders { get; set; }
        public int TotalFavorites { get; set; }
        public int PendingBookings { get; set; }
    }

    public class BuyerDashboardService
    {
        private readonly HttpClient _http;
        public BuyerDashboardService(HttpClient http) => _http = http;

        public async Task<BuyerDashboardStats> GetStatsAsync(int buyerId)
        {
            var dict = await _http.GetFromJsonAsync<Dictionary<string, int>>($"api/buyerdashboard/stats/{buyerId}");
            return new BuyerDashboardStats
            {
                TotalBookings = dict?.GetValueOrDefault("totalBookings", 0) ?? 0,
                TotalOrders = dict?.GetValueOrDefault("totalOrders", 0) ?? 0,
                TotalFavorites = dict?.GetValueOrDefault("totalFavorites", 0) ?? 0,
                PendingBookings = dict?.GetValueOrDefault("pendingBookings", 0) ?? 0,
            };
        }
    }
}
