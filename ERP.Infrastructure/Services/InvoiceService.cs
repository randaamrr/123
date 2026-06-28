using ERP.Application.DTOs;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Domain.Enums;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Services;

public class InvoiceService : IInvoiceService
{
    private readonly AppDbContext _context;

    public InvoiceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<InvoiceDto>> GetAllAsync()
    {
        return await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.SalesRep)
            .Include(i => i.Items).ThenInclude(it => it.Product)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => MapToDto(i))
            .ToListAsync();
    }

    public async Task<InvoiceDto?> GetByIdAsync(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.SalesRep)
            .Include(i => i.Items).ThenInclude(it => it.Product)
            .FirstOrDefaultAsync(i => i.Id == id);

        return invoice == null ? null : MapToDto(invoice);
    }

    public async Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto)
    {
        var invoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

        decimal totalAmount = dto.Items.Sum(i => i.Quantity * i.UnitPrice);
        decimal netAmount = totalAmount - dto.Discount;

        var invoice = new Invoice
        {
            InvoiceNumber = invoiceNumber,
            CustomerId = dto.CustomerId,
            SalesRepId = dto.SalesRepId,
            InvoiceDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            Discount = dto.Discount,
            NetAmount = netAmount,
            Status = InvoiceStatus.Draft,
            Notes = dto.Notes,
            Items = dto.Items.Select(i => new InvoiceItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.Quantity * i.UnitPrice
            }).ToList()
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        foreach (var item in invoice.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product != null)
            {
                product.CurrentQty -= item.Quantity;
            }
        }
        await _context.SaveChangesAsync();

        await _context.Entry(invoice).Reference(i => i.Customer).LoadAsync();
        await _context.Entry(invoice).Reference(i => i.SalesRep).LoadAsync();
        await _context.Entry(invoice).Collection(i => i.Items).LoadAsync();
        foreach (var item in invoice.Items)
        {
            await _context.Entry(item).Reference(i => i.Product).LoadAsync();
        }

        return MapToDto(invoice);
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice == null) return false;

        if (!Enum.TryParse<InvoiceStatus>(status, true, out var newStatus))
            return false;

        if (newStatus == InvoiceStatus.Confirmed && invoice.Status == InvoiceStatus.Draft)
        {
            foreach (var item in invoice.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    product.CurrentQty -= item.Quantity;
                }
            }
        }

        invoice.Status = newStatus;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<InvoiceDto>> GetByCustomerAsync(int customerId)
    {
        return await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.SalesRep)
            .Include(i => i.Items).ThenInclude(it => it.Product)
            .Where(i => i.CustomerId == customerId)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => MapToDto(i))
            .ToListAsync();
    }

    public async Task<List<InvoiceDto>> GetByRepTodayAsync(int repId)
    {
        var today = DateTime.UtcNow.Date;
        return await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.SalesRep)
            .Include(i => i.Items).ThenInclude(it => it.Product)
            .Where(i => i.SalesRepId == repId && i.InvoiceDate.Date == today)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => MapToDto(i))
            .ToListAsync();
    }

    private static InvoiceDto MapToDto(Invoice i)
    {
        return new InvoiceDto
        {
            Id = i.Id,
            InvoiceNumber = i.InvoiceNumber,
            CustomerId = i.CustomerId,
            CustomerName = i.Customer.Name,
            SalesRepId = i.SalesRepId,
            SalesRepName = i.SalesRep.FullName,
            InvoiceDate = i.InvoiceDate,
            TotalAmount = i.TotalAmount,
            Discount = i.Discount,
            NetAmount = i.NetAmount,
            Status = i.Status.ToString(),
            Notes = i.Notes,
            Items = i.Items.Select(it => new InvoiceItemDto
            {
                Id = it.Id,
                ProductId = it.ProductId,
                ProductName = it.Product.Name,
                Quantity = it.Quantity,
                UnitPrice = it.UnitPrice,
                TotalPrice = it.TotalPrice
            }).ToList()
        };
    }
}
