using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class LocationService
{
    private HttpClient GetClient()
    {
        var client = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
        })
        { BaseAddress = new Uri(ApiConfig.BaseUrl) };

        var token = Preferences.Get("AuthToken", "");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<List<RepLocation>> GetAllRepsLocationsAsync()
    {
        try
        {
            var client = GetClient();
            var result = await client.GetFromJsonAsync<List<RepLocation>>("api/location/reps");
            return result ?? new List<RepLocation>();
        }
        catch { return new List<RepLocation>(); }
    }

    // المدير يفتح الفاتورة يدوي للمندوب
    public async Task<bool> OverrideProximityAsync(int customerId)
    {
        try
        {
            var client = GetClient();
            var response = await client.PostAsync($"api/location/override/{customerId}", null);
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}
