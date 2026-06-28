namespace ERP.AdminApp.Services;

public static class ApiConfig
{
    // غيّر الـ IP ده لو شغّلت API على جهاز تاني
    public static string BaseUrl => "http://localhost:5000";

    public static HttpClient CreateClient()
    {
        var client = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
        })
        { BaseAddress = new Uri(BaseUrl + "/") };

        var token = Preferences.Get("AuthToken", "");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        return client;
    }
}
