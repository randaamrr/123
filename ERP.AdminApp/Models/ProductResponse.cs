namespace ERP.AdminApp.Models;

public record ProductResponse(
    int Id,
    string SKU,
    string Name,
    int CategoryId,
    string CategoryName,
    decimal CurrentQty,
    decimal SafeStockQty,
    decimal BasePrice,
    decimal PurchasePrice,
    bool IsActive
);