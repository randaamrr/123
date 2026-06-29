using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class SupplierService
{
    public async Task<List<Supplier>> GetAllSuppliersAsync()
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var result = await client.GetFromJsonAsync<List<Supplier>>("api/suppliers");
            return result ?? new List<Supplier>();
        }
        catch { return new List<Supplier>(); }
    }

    public async Task<Supplier?> GetSupplierByIdAsync(int id)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            return await client.GetFromJsonAsync<Supplier>($"api/suppliers/{id}");
        }
        catch { return null; }
    }

    public async Task<bool> AddSupplierAsync(CreateSupplierRequest request)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var response = await client.PostAsJsonAsync("api/suppliers", new
            {
                Code          = request.Code,
                Name          = request.Name,
                Phone         = request.Phone,
                Email         = request.Email,
                Address       = request.Address,
                ContactPerson = request.ContactPerson
            });
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> UpdateSupplierAsync(int id, CreateSupplierRequest request)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var response = await client.PutAsJsonAsync($"api/suppliers/{id}", new
            {
                Code          = request.Code,
                Name          = request.Name,
                Phone         = request.Phone,
                Email         = request.Email,
                Address       = request.Address,
                ContactPerson = request.ContactPerson
            });
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> DeleteSupplierAsync(int id)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var response = await client.DeleteAsync($"api/suppliers/{id}");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}
