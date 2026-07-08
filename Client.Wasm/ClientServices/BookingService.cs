using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class BookingService
    {
        private readonly HttpClient _http;
        public BookingService(HttpClient http) => _http = http;

        public async Task<List<Booking>> GetAllAsync() =>
            await _http.GetFromJsonAsync<List<Booking>>("api/booking") ?? new();

        public async Task<Booking?> GetByIdAsync(int id) =>
            await _http.GetFromJsonAsync<Booking>($"api/booking/{id}");

        public async Task<Booking?> AddAsync(Booking booking)
        {
            var response = await _http.PostAsJsonAsync("api/booking", booking);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Booking>();
            return null;
        }

        public async Task<List<Booking>> GetMyBookingsAsync() =>
            await _http.GetFromJsonAsync<List<Booking>>("api/booking/my") ?? new();

        public async Task<List<Booking>> GetRequestsAsync() =>
            await _http.GetFromJsonAsync<List<Booking>>("api/booking/requests") ?? new();

        public async Task<List<Booking>> GetByProviderAllAsync() =>
            await _http.GetFromJsonAsync<List<Booking>>("api/booking/requests/all") ?? new();

        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            var response = await _http.PutAsJsonAsync($"api/booking/{id}/status", status);
            return response.IsSuccessStatusCode;
        }
    }
}
