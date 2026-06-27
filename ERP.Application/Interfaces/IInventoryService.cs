using ERP.Application.DTOs;

namespace ERP.Application.Interfaces;

public interface IInventoryService
{
    Task<List<InventoryTransactionDto>> GetTransactionsAsync(int? productId = null);
    Task<InventoryTransactionDto> AddTransactionAsync(CreateInventoryTransactionDto dto, int userId);
}
