namespace ERP.SalesRepApp.Services;

public static class ApiConfig
{
    public static string BaseUrl => "https://localhost:7000";

    public static HttpClient CreateClient()
    {
        var client = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
        })
        { BaseAddress = new Uri(BaseUrl) };

        var token = Preferences.Get("AuthToken", "");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        return client;
    }
}
