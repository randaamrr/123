using ERP.Application.DTOs;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Domain.Enums;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _context;

    public InventoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryTransactionDto>> GetTransactionsAsync(int? productId = null)
    {
        var query = _context.InventoryTransactions
            .Include(t => t.Product)
            .AsQueryable();

        if (productId.HasValue)
            query = query.Where(t => t.ProductId == productId.Value);

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new InventoryTransactionDto
            {
                Id = t.Id,
                ProductId = t.ProductId,
                ProductName = t.Product.Name,
                TransactionType = t.TransactionType.ToString(),
                Quantity = t.Quantity,
                Notes = t.Notes,
                CreatedBy = t.CreatedBy,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<InventoryTransactionDto> AddTransactionAsync(CreateInventoryTransactionDto dto, int userId)
    {
        if (!Enum.TryParse<TransactionType>(dto.TransactionType, true, out var type))
            throw new ArgumentException("نوع العملية غير صحيح");

        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null)
            throw new ArgumentException("المنتج غير موجود");

        var transaction = new InventoryTransaction
        {
            ProductId = dto.ProductId,
            TransactionType = type,
            Quantity = dto.Quantity,
            Notes = dto.Notes,
            CreatedBy = userId
        };

        switch (type)
        {
            case TransactionType.StockIn:
            case TransactionType.Return:
                product.CurrentQty += dto.Quantity;
                break;
            case TransactionType.StockOut:
                product.CurrentQty -= dto.Quantity;
                break;
            case TransactionType.Adjustment:
                product.CurrentQty = dto.Quantity;
                break;
        }

        _context.InventoryTransactions.Add(transaction);
        await _context.SaveChangesAsync();

        return new InventoryTransactionDto
        {
            Id = transaction.Id,
            ProductId = transaction.ProductId,
            ProductName = product.Name,
            TransactionType = transaction.TransactionType.ToString(),
            Quantity = transaction.Quantity,
            Notes = transaction.Notes,
            CreatedBy = transaction.CreatedBy,
            CreatedAt = transaction.CreatedAt
        };
    }
}
