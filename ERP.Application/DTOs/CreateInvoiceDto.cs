namespace ERP.Application.DTOs;

public class CreateInvoiceDto
{
    public int CustomerId { get; set; }
    public int SalesRepId { get; set; }
    public decimal Discount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public List<CreateInvoiceItemDto> Items { get; set; } = new();
}
