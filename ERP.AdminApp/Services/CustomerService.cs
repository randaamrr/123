using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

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

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            return await client.GetFromJsonAsync<Customer>($"api/customers/{id}");
        }
        catch { return null; }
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

    public async Task<bool> UpdateCustomerAsync(int id, CreateCustomerRequest request)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var response = await client.PutAsJsonAsync($"api/customers/{id}", new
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

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var response = await client.DeleteAsync($"api/customers/{id}");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}
