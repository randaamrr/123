namespace ERP.Application.DTOs;

public class CreateProductDto
{
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal SafeStockQty { get; set; }
    public decimal BasePrice { get; set; }
    public decimal PurchasePrice { get; set; }
}
