namespace ERP.Application.DTOs;

public class CreateInvoiceDto
{
    public string InvoiceType { get; set; } = "Sale";
    public int? CustomerId { get; set; }
    public int? SupplierId { get; set; }
    public int SalesRepId { get; set; }
    public decimal Discount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public List<CreateInvoiceItemDto> Items { get; set; } = new();
}
