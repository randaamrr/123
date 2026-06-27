using System.Net.Http.Json;
using ERP.AdminApp.Data;
using ERP.AdminApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.AdminApp.Services;

public class AuthService
{
    private readonly LocalDbContext _context;
    private readonly HttpClient _httpClient;

    // true = دخول بـ SQLite المحلية / false = دخول بالـ API الحقيقي
    private const bool UseLocalDb = false;

    public AuthService(LocalDbContext context)
    {
        _context = context;
        _httpClient = new HttpClient(new HttpClientHandler
        {
            // عشان يقبل الـ SSL في Development
            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
        })
        {
            BaseAddress = new Uri(ApiConfig.BaseUrl)
        };
    }

    public async Task<AuthResponse> LoginAsync(string username, string password)
    {
        // ─── وضع SQLite المحلية ───────────────────────────────────────
        if (UseLocalDb)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

                if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                    return new AuthResponse { Success = false, Message = "اسم المستخدم أو كلمة المرور غير صحيحة" };

                return new AuthResponse
                {
                    Success = true,
                    Token   = user.Id.ToString(),
                    Message = "تم تسجيل الدخول بنجاح",
                    Role    = user.Role
                };
            }
            catch (Exception ex)
            {
                return new AuthResponse { Success = false, Message = $"خطأ: {ex.Message}" };
            }
        }

        // ─── وضع API الحقيقي ─────────────────────────────────────────
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", new
            {
                Username = username,
                Password = password
            });

            if (!response.IsSuccessStatusCode)
                return new AuthResponse { Success = false, Message = "خطأ في الاتصال بالسيرفر" };

            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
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
