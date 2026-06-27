using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class InvoiceService
{
    public async Task<List<Invoice>> GetAllInvoicesAsync()
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var result = await client.GetFromJsonAsync<List<InvoiceApi>>("api/invoices");
            return (result ?? new()).Select(MapToInvoice).ToList();
        }
        catch { return new List<Invoice>(); }
    }

    public async Task<Invoice?> GetInvoiceByIdAsync(int id)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var result = await client.GetFromJsonAsync<InvoiceApi>($"api/invoices/{id}");
            return result == null ? null : MapToInvoice(result);
        }
        catch { return null; }
    }

    private Invoice MapToInvoice(InvoiceApi a) => new Invoice
    {
        Id           = a.Id,
        InvoiceNo    = a.InvoiceNumber,
        CustomerId   = a.CustomerId,
        CustomerName = a.CustomerName,
        SalesRepId   = a.SalesRepId,
        RepName      = a.SalesRepName,
        Date         = a.InvoiceDate,
        Total        = a.TotalAmount,
        Discount     = a.Discount,
        NetAmount    = a.NetAmount,
        Status       = a.Status,
        Notes        = a.Notes,
        Items        = a.Items.Select(i => new InvoiceItem
        {
            Id          = i.Id,
            ProductId   = i.ProductId,
            ProductName = i.ProductName,
            Quantity    = i.Quantity,
            UnitPrice   = i.UnitPrice,
            Total       = i.TotalPrice
        }).ToList()
    };

    // Helper classes
    private class InvoiceApi
    {
        public int    Id            { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int    CustomerId    { get; set; }
        public string CustomerName  { get; set; } = string.Empty;
        public int    SalesRepId    { get; set; }
        public string SalesRepName  { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount  { get; set; }
        public decimal Discount     { get; set; }
        public decimal NetAmount    { get; set; }
        public string Status        { get; set; } = string.Empty;
        public string Notes         { get; set; } = string.Empty;
        public List<InvoiceItemApi> Items { get; set; } = new();
    }

    private class InvoiceItemApi
    {
        public int     Id          { get; set; }
        public int     ProductId   { get; set; }
        public string  ProductName { get; set; } = string.Empty;
        public decimal Quantity    { get; set; }
        public decimal UnitPrice   { get; set; }
        public decimal TotalPrice  { get; set; }
    }
}
