using ERP.Application.DTOs;
using ERP.Application.Interfaces;
using ERP.Domain.Entities;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CustomerDto>> GetAllAsync()
    {
        return await _context.Customers
            .Where(c => c.IsActive)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Phone = c.Phone,
                Address = c.Address,
                CreditLimit = c.CreditLimit,
                Balance = c.Balance,
                IsActive = c.IsActive
            })
            .ToListAsync();
    }

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .Where(c => c.Id == id)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Phone = c.Phone,
                Address = c.Address,
                CreditLimit = c.CreditLimit,
                Balance = c.Balance,
                IsActive = c.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
    {
        var customer = new Customer
        {
            Code = dto.Code,
            Name = dto.Name,
            Phone = dto.Phone,
            Address = dto.Address,
            CreditLimit = dto.CreditLimit,
            Balance = 0,
            IsActive = true
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return new CustomerDto
        {
            Id = customer.Id,
            Code = customer.Code,
            Name = customer.Name,
            Phone = customer.Phone,
            Address = customer.Address,
            CreditLimit = customer.CreditLimit,
            Balance = customer.Balance,
            IsActive = customer.IsActive
        };
    }

    public async Task<bool> UpdateAsync(int id, CreateCustomerDto dto)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return false;

        customer.Code = dto.Code;
        customer.Name = dto.Name;
        customer.Phone = dto.Phone;
        customer.Address = dto.Address;
        customer.CreditLimit = dto.CreditLimit;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return false;

        customer.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}
