using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;

    public AuthService()
    {
        _httpClient = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
        })
        {
            BaseAddress = new Uri(ApiConfig.BaseUrl)
        };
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
                return new AuthResponse { Success = false, Message = "اسم المستخدم أو كلمة المرور غير صحيحة" };

            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();

            if (result?.Success == true && !string.IsNullOrEmpty(result.Token))
                Preferences.Set("AuthToken", result.Token);

            return result ?? new AuthResponse { Success = false, Message = "خطأ في قراءة الرد" };
        }
        catch (Exception ex)
        {
            return new AuthResponse { Success = false, Message = $"خطأ في الاتصال: {ex.Message}" };
        }
    }

    public Task<bool> LogoutAsync()
    {
        Preferences.Remove("AuthToken");
        Preferences.Remove("UserRole");
        return Task.FromResult(true);
    }
}
