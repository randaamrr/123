using ERP.Application.DTOs;

namespace ERP.Application.Interfaces;

public interface IInvoiceService
{
    Task<List<InvoiceDto>> GetAllAsync();
    Task<InvoiceDto?> GetByIdAsync(int id);
    Task<InvoiceDto> CreateAsync(CreateInvoiceDto dto);
    Task<bool> UpdateStatusAsync(int id, string status);
    Task<List<InvoiceDto>> GetByCustomerAsync(int customerId);
    Task<List<InvoiceDto>> GetByRepTodayAsync(int repId);
}
