namespace ERP.AdminApp.Models;

public record UpdateProductRequest(
    string SKU,
    string Name,
    int CategoryId,
    decimal SafeStockQty,
    decimal BasePrice,
    decimal PurchasePrice,
    bool IsActive
);
