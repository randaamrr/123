using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class InventoryService
{
    // المخزون الحالي بييجي من المنتجات نفسها
    public async Task<List<InventoryItem>> GetInventoryAsync()
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var products = await client.GetFromJsonAsync<List<Product>>("api/products");
            return (products ?? new()).Select(p => new InventoryItem
            {
                ProductId    = p.Id,
                SKU          = p.SKU,
                ProductName  = p.Name,
                CategoryName = p.CategoryName,
                CurrentQty   = p.CurrentQty,
                SafeStockQty = p.SafeStockQty
            }).ToList();
        }
        catch { return new List<InventoryItem>(); }
    }

    // حركات المخزون
    public async Task<List<StockMovement>> GetMovementsAsync()
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var result = await client.GetFromJsonAsync<List<StockMovementApi>>("api/inventory");
            return (result ?? new()).Select(t => new StockMovement
            {
                Id          = t.Id,
                ProductId   = t.ProductId,
                ProductName = t.ProductName,
                Type        = t.TransactionType,
                Quantity    = t.Quantity,
                Note        = t.Notes,
                Date        = t.CreatedAt
            }).ToList();
        }
        catch { return new List<StockMovement>(); }
    }

    public async Task<bool> AddMovementAsync(int productId, string type, decimal qty, string note)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var response = await client.PostAsJsonAsync("api/inventory", new
            {
                ProductId       = productId,
                TransactionType = type == "وارد" ? "StockIn" : "StockOut",
                Quantity        = qty,
                Notes           = note
            });
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // Helper class لقراءة رد الـ API
    private class StockMovementApi
    {
        public int      Id              { get; set; }
        public int      ProductId       { get; set; }
        public string   ProductName     { get; set; } = string.Empty;
        public string   TransactionType { get; set; } = string.Empty;
        public decimal  Quantity        { get; set; }
        public string   Notes           { get; set; } = string.Empty;
        public DateTime CreatedAt       { get; set; }
    }
}
