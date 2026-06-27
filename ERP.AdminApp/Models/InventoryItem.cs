namespace ERP.AdminApp.Models;

public class InventoryItem
{
    public int     ProductId    { get; set; }
    public string  SKU          { get; set; } = string.Empty;
    public string  ProductName  { get; set; } = string.Empty;
    public string  CategoryName { get; set; } = string.Empty;
    public decimal CurrentQty   { get; set; }
    public decimal SafeStockQty { get; set; }

    // حالة المخزون
    public bool IsOutOfStock  => CurrentQty == 0;
    public bool IsLowStock    => CurrentQty > 0 && CurrentQty <= SafeStockQty;
    public bool IsHealthy     => CurrentQty > SafeStockQty;

    public string StatusText =>
        IsOutOfStock ? "نفذ المخزون" :
        IsLowStock   ? "مخزون منخفض" :
                       "مخزون جيد";

    public string StatusColor =>
        IsOutOfStock ? "#F44336" :
        IsLowStock   ? "#FF9800" :
                       "#4CAF50";
}
