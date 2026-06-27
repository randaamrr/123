using ERP.Application.DTOs;

namespace ERP.Application.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
}
