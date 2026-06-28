namespace ERP.SalesRepApp.Models;

public record CreateCustomerRequest(
    string  Code,
    string  Name,
    string  Phone,
    string  Address,
    decimal CreditLimit
);
