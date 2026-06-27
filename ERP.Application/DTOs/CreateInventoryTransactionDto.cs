namespace ERP.Application.DTOs;

public class CreateInventoryTransactionDto
{
    public int ProductId { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Notes { get; set; } = string.Empty;
}
