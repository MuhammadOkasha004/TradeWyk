using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class ChatService
    {
        private readonly HttpClient _http;
        public ChatService(HttpClient http) => _http = http;

        public async Task<List<ChatMessage>> GetConversationAsync(int userId1, int userId2) =>
            await _http.GetFromJsonAsync<List<ChatMessage>>($"api/chat/conversation?userId1={userId1}&userId2={userId2}") ?? new();

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            var result = await _http.GetFromJsonAsync<Dictionary<string, int>>($"api/chat/unread-count/{userId}");
            return result?.GetValueOrDefault("count", 0) ?? 0;
        }

        public async Task<List<ChatMessage>> GetRecentAsync(int userId) =>
            await _http.GetFromJsonAsync<List<ChatMessage>>($"api/chat/recent/{userId}") ?? new();
    }
}
