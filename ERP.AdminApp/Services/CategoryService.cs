using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class CategoryService
{
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        try
        {
            var client = ApiConfig.CreateClient();
            var result = await client.GetFromJsonAsync<List<Category>>("api/categories");
            return result ?? new List<Category>();
        }
        catch { return new List<Category>(); }
    }

    public async Task<bool> AddCategoryAsync(CreateCategoryRequest request)
    {
        try
        {
            var client = ApiConfig.CreateClient();
            // Categories مش عندها Create في الـ API لحد دلوقتي
            // هنرجع false لحد ما يتضاف
            return false;
        }
        catch { return false; }
    }

    public Task<bool> DeleteCategoryAsync(int id) => Task.FromResult(false);
}
