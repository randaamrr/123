using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using ERP.SalesRepApp.Models;

namespace ERP.SalesRepApp.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;

    public AuthService()
    {
        _httpClient = ApiConfig.CreateClient();
    }

    public async Task<AuthResponse> LoginAsync(string username, string password)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", new
            {
                Username = username,
                Password = password
            });

            if (!response.IsSuccessStatusCode)
                return new AuthResponse { Success = false, Message = "Server connection error" };

            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
            return result ?? new AuthResponse { Success = false, Message = "Error reading response" };
        }
        catch (Exception ex)
        {
            return new AuthResponse { Success = false, Message = $"Connection error: {ex.Message}" };
        }
    }

    public string? ExtractUserIdFromToken(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            return jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier
                || c.Type == "nameid")?.Value;
        }
        catch
        {
            return null;
        }
    }

    public Task<bool> LogoutAsync()
    {
        Preferences.Remove("AuthToken");
        Preferences.Remove("UserRole");
        Preferences.Remove("UserId");
        return Task.FromResult(true);
    }
}
