namespace ERP.SalesRepApp.Models;

public class Invoice
{
    public int      Id           { get; set; }
    public string   InvoiceNo    { get; set; } = string.Empty;
    public int      CustomerId   { get; set; }
    public string   CustomerName { get; set; } = string.Empty;
    public int      SalesRepId   { get; set; }
    public string   RepName      { get; set; } = string.Empty;
    public DateTime Date         { get; set; }
    public decimal  Total        { get; set; }
    public decimal  Discount     { get; set; }
    public decimal  NetAmount    { get; set; }
    public string   Status       { get; set; } = string.Empty;
    public string   Notes        { get; set; } = string.Empty;
    public List<InvoiceItem> Items { get; set; } = new();

    public string StatusColor =>
        Status == "Paid"    ? "#4CAF50" :
        Status == "Partial" ? "#FF9800" : "#F44336";

    public string StatusArabic =>
        Status == "Paid"    ? "مدفوعة"       :
        Status == "Partial" ? "جزئية"        : "غير مدفوعة";
}
