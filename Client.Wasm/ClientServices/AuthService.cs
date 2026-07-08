using System.Net.Http.Json;
using Tradewyk.Domain.Entities;

namespace Tradewyk.Client.Wasm.ClientServices
{
    public class AuthService
    {
        private readonly HttpClient _http;

        public AuthService(HttpClient http)
        {
            _http = http;
        }

        public async Task<AuthResult?> RegisterAsync(string email, string password, string role)
        {
            var user = new User { Email = email, PasswordHash = password, Role = role };
            var response = await _http.PostAsJsonAsync("api/auth/register", user);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<AuthResult>();
            return null;
        }

        public async Task<AuthResult?> LoginAsync(string email, string password)
        {
            var login = new User { Email = email, PasswordHash = password };
            var response = await _http.PostAsJsonAsync("api/auth/login", login);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<AuthResult>();
            return null;
        }

        public async Task LogoutAsync()
        {
            await _http.PostAsync("api/auth/logout", null);
        }
    }

    public class AuthResult
    {
        public string Token { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? FullName { get; set; }
    }
}
