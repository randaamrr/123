namespace ERP.AdminApp.Models;

public class Product
{
    public int     Id            { get; set; }
    public string  SKU           { get; set; } = string.Empty;
    public string  Name          { get; set; } = string.Empty;
    public int     CategoryId    { get; set; }
    public string  CategoryName  { get; set; } = string.Empty;
    public decimal CurrentQty    { get; set; }
    public decimal SafeStockQty  { get; set; }
    public decimal BasePrice     { get; set; }
    public decimal PurchasePrice { get; set; }
    public bool    IsActive      { get; set; }

    // تنبيه لو الكمية وصلت أو أقل من الحد الآمن
    public bool IsLowStock => CurrentQty <= SafeStockQty;
}
