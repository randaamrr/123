using System.Net.Http.Headers;
using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class ProductService
{
    // true = Mock Data / false = API حقيقي
    private const bool UseMockData = false;

    private static readonly List<Product> _mockProducts = new()
    {
        new Product { Id=1, SKU="SKU-001", Name="زيت عباد الشمس", CategoryId=1, CategoryName="زيوت",    CurrentQty=120, SafeStockQty=20, BasePrice=85.00m,  PurchasePrice=70.00m, IsActive=true },
        new Product { Id=2, SKU="SKU-002", Name="عصير برتقال",     CategoryId=2, CategoryName="مشروبات", CurrentQty=80,  SafeStockQty=15, BasePrice=25.00m,  PurchasePrice=18.00m, IsActive=true },
        new Product { Id=3, SKU="SKU-003", Name="صابون غسيل",      CategoryId=3, CategoryName="منظفات", CurrentQty=10,  SafeStockQty=25, BasePrice=45.00m,  PurchasePrice=30.00m, IsActive=true },
        new Product { Id=4, SKU="SKU-004", Name="أرز بسمتي",       CategoryId=4, CategoryName="أغذية",  CurrentQty=200, SafeStockQty=50, BasePrice=60.00m,  PurchasePrice=48.00m, IsActive=true },
        new Product { Id=5, SKU="SKU-005", Name="زيت ذرة",         CategoryId=1, CategoryName="زيوت",   CurrentQty=5,   SafeStockQty=20, BasePrice=75.00m,  PurchasePrice=60.00m, IsActive=true },
    };
    private static int _nextId = 6;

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
                new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        if (UseMockData) return _mockProducts.ToList();
        try
        {
            var client = GetClient();
            var result = await client.GetFromJsonAsync<List<Product>>("api/products");
            return result ?? new List<Product>();
        }
        catch { return new List<Product>(); }
    }

    public async Task<bool> AddProductAsync(CreateProductRequest request, string categoryName)
    {
        if (UseMockData)
        {
            _mockProducts.Add(new Product
            {
                Id=_nextId++, SKU=request.SKU, Name=request.Name,
                CategoryId=request.CategoryId, CategoryName=categoryName,
                CurrentQty=0, SafeStockQty=request.SafeStockQty,
                BasePrice=request.BasePrice, PurchasePrice=request.PurchasePrice, IsActive=true
            });
            return true;
        }
        try
        {
            var client = GetClient();
            var response = await client.PostAsJsonAsync("api/products", new
            {
                request.SKU, request.Name, request.CategoryId,
                request.SafeStockQty, request.BasePrice, request.PurchasePrice
            });
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> UpdateProductAsync(int id, UpdateProductRequest request, string categoryName)
    {
        if (UseMockData)
        {
            var p = _mockProducts.FirstOrDefault(p => p.Id == id);
            if (p == null) return false;
            p.SKU=request.SKU; p.Name=request.Name; p.CategoryId=request.CategoryId;
            p.CategoryName=categoryName; p.SafeStockQty=request.SafeStockQty;
            p.BasePrice=request.BasePrice; p.PurchasePrice=request.PurchasePrice;
            p.IsActive=request.IsActive;
            return true;
        }
        try
        {
            var client = GetClient();
            var response = await client.PutAsJsonAsync($"api/products/{id}", new
            {
                request.SKU, request.Name, request.CategoryId,
                request.SafeStockQty, request.BasePrice, request.PurchasePrice
            });
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        if (UseMockData)
        {
            var p = _mockProducts.FirstOrDefault(p => p.Id == id);
            if (p == null) return false;
            _mockProducts.Remove(p);
            return true;
        }
        try
        {
            var client = GetClient();
            var response = await client.DeleteAsync($"api/products/{id}");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}
