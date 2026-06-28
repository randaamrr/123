using System.Net.Http.Json;

namespace ERP.SalesRepApp.Services;

public class LocationService : IDisposable
{
    private readonly HttpClient _httpClient;
    private Timer? _timer;
    private bool _isTracking = false;

    public double LastLatitude  { get; private set; }
    public double LastLongitude { get; private set; }
    public bool   HasLocation   { get; private set; }

    public LocationService()
    {
        _httpClient = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
        })
        { BaseAddress = new Uri(ApiConfig.BaseUrl) };
    }

    // بدأ التتبع أوتوماتيك كل 30 ثانية
    public void StartTracking(string token)
    {
        if (_isTracking) return;
        _isTracking = true;

        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        _timer = new Timer(async _ => await SendLocationAsync(), null,
            TimeSpan.Zero, TimeSpan.FromSeconds(30));
    }

    public void StopTracking()
    {
        _isTracking = false;
        _timer?.Dispose();
        _timer = null;
    }

    private async Task SendLocationAsync()
    {
        try
        {
            var location = await Geolocation.GetLocationAsync(new GeolocationRequest
            {
                DesiredAccuracy = GeolocationAccuracy.High,
                Timeout         = TimeSpan.FromSeconds(10)
            });

            if (location == null) return;

            LastLatitude  = location.Latitude;
            LastLongitude = location.Longitude;
            HasLocation   = true;

            await _httpClient.PostAsJsonAsync("api/location/update", new
            {
                Latitude  = location.Latitude,
                Longitude = location.Longitude
            });
        }
        catch { /* فشل هادي */ }
    }

    // فحص المسافة من العميل (في الموبايل)
    public async Task<(bool isNear, double distance)> CheckProximityAsync(int customerId)
    {
        try
        {
            var location = await Geolocation.GetLocationAsync(new GeolocationRequest
            {
                DesiredAccuracy = GeolocationAccuracy.High,
                Timeout         = TimeSpan.FromSeconds(10)
            });

            if (location == null) return (false, 0);

            LastLatitude  = location.Latitude;
            LastLongitude = location.Longitude;

            var response = await _httpClient.PostAsJsonAsync("api/location/check-proximity", new
            {
                RepLatitude  = location.Latitude,
                RepLongitude = location.Longitude,
                CustomerId   = customerId
            });

            if (!response.IsSuccessStatusCode) return (false, 0);

            var result = await response.Content.ReadFromJsonAsync<ProximityResult>();
            return (result?.IsNearby ?? false, result?.DistanceMeters ?? 0);
        }
        catch { return (false, 0); }
    }

    public void Dispose()
    {
        StopTracking();
        _httpClient.Dispose();
    }

    private class ProximityResult
    {
        public bool   IsNearby       { get; set; }
        public double DistanceMeters { get; set; }
        public bool   GpsOverride    { get; set; }
    }
}
