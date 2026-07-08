using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;

namespace Tradewyk.Client.Wasm.Auth
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly IJSRuntime _js;
        private readonly HttpClient _http;
        private AuthenticationState? _cachedState;
        private bool _cacheValid;

        private static readonly TimeSpan ExpiryBuffer = TimeSpan.FromSeconds(30);

        public CustomAuthenticationStateProvider(IJSRuntime js, HttpClient http)
        {
            _js = js;
            _http = http;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            if (_cacheValid && _cachedState != null)
                return _cachedState;

            _cachedState = await LoadAuthenticationState();
            _cacheValid = true;
            return _cachedState;
        }

        private async Task<AuthenticationState> LoadAuthenticationState()
        {
            try
            {
                var token = await _js.InvokeAsync<string>("localStorage.getItem", "authToken");
                if (string.IsNullOrEmpty(token))
                    return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                if (jwtToken.ValidTo.Add(ExpiryBuffer) < DateTime.UtcNow)
                {
                    await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
                    return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
                }

                var claims = jwtToken.Claims.ToList();
                var identity = new ClaimsIdentity(claims, "jwt");
                var principal = new ClaimsPrincipal(identity);
                return new AuthenticationState(principal);
            }
            catch
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }
        }

        public async Task NotifyAuthenticationStateChanged(string token)
        {
            _cacheValid = false;
            _cachedState = null;

            if (string.IsNullOrEmpty(token))
            {
                await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
            }
            else
            {
                await _js.InvokeVoidAsync("localStorage.setItem", "authToken", token);
            }

            var authState = await GetAuthenticationStateAsync();
            NotifyAuthenticationStateChanged(Task.FromResult(authState));
        }

        public async Task Logout()
        {
            Console.WriteLine("[CustomAuth] Logout: removing token from localStorage...");
            await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
            Console.WriteLine("[CustomAuth] Logout: token removed, notifying state change...");

            _cacheValid = false;
            _cachedState = null;

            var identity = new ClaimsPrincipal(new ClaimsIdentity());
            var state = new AuthenticationState(identity);

            _cachedState = state;
            _cacheValid = true;

            base.NotifyAuthenticationStateChanged(Task.FromResult(state));
            Console.WriteLine("[CustomAuth] Logout: auth state notified");
        }

        public void InvalidateCache()
        {
            _cacheValid = false;
            _cachedState = null;
        }
    }
}
