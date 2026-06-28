using ERP.Application.DTOs;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                SKU = p.SKU,
                Name = p.Name,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                CurrentQty = p.CurrentQty,
                SafeStockQty = p.SafeStockQty,
                BasePrice = p.BasePrice,
                PurchasePrice = p.PurchasePrice,
                IsActive = p.IsActive
            })
            .ToListAsync();
    }

    public async Task<List<ProductDto>> GetActiveAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.CurrentQty > 0)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                SKU = p.SKU,
                Name = p.Name,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                CurrentQty = p.CurrentQty,
                SafeStockQty = p.SafeStockQty,
                BasePrice = p.BasePrice,
                PurchasePrice = p.PurchasePrice,
                IsActive = p.IsActive
            })
            .ToListAsync();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                SKU = p.SKU,
                Name = p.Name,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                CurrentQty = p.CurrentQty,
                SafeStockQty = p.SafeStockQty,
                BasePrice = p.BasePrice,
                PurchasePrice = p.PurchasePrice,
                IsActive = p.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            SKU = dto.SKU,
            Name = dto.Name,
            CategoryId = dto.CategoryId,
            SafeStockQty = dto.SafeStockQty,
            BasePrice = dto.BasePrice,
            PurchasePrice = dto.PurchasePrice,
            CurrentQty = 0,
            IsActive = true
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await _context.Entry(product).Reference(p => p.Category).LoadAsync();

        return new ProductDto
        {
            Id = product.Id,
            SKU = product.SKU,
            Name = product.Name,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.Name,
            CurrentQty = product.CurrentQty,
            SafeStockQty = product.SafeStockQty,
            BasePrice = product.BasePrice,
            PurchasePrice = product.PurchasePrice,
            IsActive = product.IsActive
        };
    }

    public async Task<bool> UpdateAsync(int id, CreateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return false;

        product.SKU = dto.SKU;
        product.Name = dto.Name;
        product.CategoryId = dto.CategoryId;
        product.SafeStockQty = dto.SafeStockQty;
        product.BasePrice = dto.BasePrice;
        product.PurchasePrice = dto.PurchasePrice;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return false;

        product.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}
