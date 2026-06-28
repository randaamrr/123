using System.Net.Http.Json;
using ERP.SalesRepApp.Models;

namespace ERP.SalesRepApp.Services;

public class ProductService
{
    public async Task<List<Product>> GetActiveProductsAsync()
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var result = await client.GetFromJsonAsync<List<Product>>("api/products");
            return result?.Where(p => p.IsActive).ToList() ?? new List<Product>();
        }
        catch { return new List<Product>(); }
    }
}
