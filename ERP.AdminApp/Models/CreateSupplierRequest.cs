namespace ERP.AdminApp.Models;

public record CreateSupplierRequest(
    string Code,
    string Name,
    string Phone,
    string Email,
    string Address,
    string ContactPerson
);
