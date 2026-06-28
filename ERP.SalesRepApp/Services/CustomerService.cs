using System.Net.Http.Json;
using ERP.SalesRepApp.Models;

namespace ERP.SalesRepApp.Services;

public class CustomerService
{
    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var result = await client.GetFromJsonAsync<List<Customer>>("api/customers");
            return result ?? new List<Customer>();
        }
        catch { return new List<Customer>(); }
    }

    public async Task<bool> AddCustomerAsync(CreateCustomerRequest request)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var response = await client.PostAsJsonAsync("api/customers", new
            {
                Code        = request.Code,
                Name        = request.Name,
                Phone       = request.Phone,
                Address     = request.Address,
                CreditLimit = request.CreditLimit
            });
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}
