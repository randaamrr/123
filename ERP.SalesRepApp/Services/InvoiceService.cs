using System.Net.Http.Json;
using ERP.SalesRepApp.Models;

namespace ERP.SalesRepApp.Services;

public class InvoiceService
{
    public async Task<Invoice?> CreateInvoiceAsync(CreateInvoiceRequest request)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var response = await client.PostAsJsonAsync("api/invoices", request);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<Invoice>();
        }
        catch { return null; }
    }

    public async Task<List<Invoice>> GetTodayInvoicesAsync(int repId)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var result = await client.GetFromJsonAsync<List<Invoice>>($"api/invoices/rep/{repId}/today");
            return result ?? new List<Invoice>();
        }
        catch { return new List<Invoice>(); }
    }
}
