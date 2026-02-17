using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace WebUI.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly CustomAuthStateProvider _authStateProvider;
    private readonly LocalStorage _localStorage;

    public AuthService(
        HttpClient http,
        CustomAuthStateProvider authStateProvider,
        LocalStorage localStorage)
    {
        _http = http;
        _authStateProvider = authStateProvider;
        _localStorage = localStorage;
    }

    public async Task<bool> Login(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("/api/Users/login", new
        {
            email,
            password
        });

        if (!response.IsSuccessStatusCode)
            return false;

        var result = await response.Content.ReadFromJsonAsync<LoginResult>();

        await _localStorage.SetItemAsync("accessToken", result.AccessToken);

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", result.AccessToken);

        _authStateProvider.MarkUserAsAuthenticated(email);

        return true;
    }

    public async Task<bool> Register(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("/api/Users/register", new
        {
            email,
            password
        });

        return response.IsSuccessStatusCode;
    }

    public async Task Logout()
    {
        await _localStorage.RemoveItemAsync("accessToken");

        _http.DefaultRequestHeaders.Authorization = null;

        _authStateProvider.MarkUserAsLoggedOut();
    }

    private class LoginResult
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public int ExpiresIn { get; set; }
        public string TokenType { get; set; }
    }
}
