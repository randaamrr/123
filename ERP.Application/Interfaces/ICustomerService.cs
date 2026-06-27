using ERP.Application.DTOs;

namespace ERP.Application.Interfaces;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync();
    Task<CustomerDto?> GetByIdAsync(int id);
    Task<CustomerDto> CreateAsync(CreateCustomerDto dto);
    Task<bool> UpdateAsync(int id, CreateCustomerDto dto);
    Task<bool> DeleteAsync(int id);
}
