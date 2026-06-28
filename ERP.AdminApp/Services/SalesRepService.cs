using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class SalesRepService
{
    public async Task<List<SalesRep>> GetAllRepsAsync()
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var result = await client.GetFromJsonAsync<List<SalesRepApi>>("api/salesreps");
            return (result ?? new()).Select(r => new SalesRep
            {
                Id           = r.Id,
                Name         = r.FullName,
                Phone        = r.Username,
                LastLocation = "غير محدد",
                LastSeen     = null,
                TodaySales   = r.TodaySales,
                InvoiceCount = r.InvoiceCount
            }).ToList();
        }
        catch { return new List<SalesRep>(); }
    }

    public async Task<bool> AddRepAsync(string fullName, string username, string password)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var response = await client.PostAsJsonAsync("api/salesreps", new
            {
                FullName = fullName,
                Username = username,
                Password = password,
                Role = "SalesRep"
            });
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var response = await client.PatchAsync($"api/salesreps/{id}/toggle", null);
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    private class SalesRepApi
    {
        public int     Id           { get; set; }
        public string  Username     { get; set; } = string.Empty;
        public string  FullName     { get; set; } = string.Empty;
        public bool    IsActive     { get; set; }
        public decimal TodaySales   { get; set; }
        public int     InvoiceCount { get; set; }
    }
}
