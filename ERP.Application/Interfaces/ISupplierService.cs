using ERP.Application.DTOs;

namespace ERP.Application.Interfaces;

public interface ISupplierService
{
    Task<List<SupplierDto>> GetAllAsync();
    Task<SupplierDto?> GetByIdAsync(int id);
    Task<SupplierDto> CreateAsync(CreateSupplierDto dto);
    Task<bool> UpdateAsync(int id, CreateSupplierDto dto);
    Task<bool> DeleteAsync(int id);
}
