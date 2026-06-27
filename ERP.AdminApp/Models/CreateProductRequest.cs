namespace ERP.AdminApp.Models;

public record CreateProductRequest(
    string SKU,
    string Name,
    int CategoryId,
    decimal SafeStockQty,
    decimal BasePrice,
    decimal PurchasePrice
);