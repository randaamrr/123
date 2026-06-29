using Microsoft.Extensions.Logging;
using ERP.AdminApp.Services;
using ERP.AdminApp.Views;

namespace ERP.AdminApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<ProductService>();
        builder.Services.AddSingleton<CategoryService>();
        builder.Services.AddSingleton<InventoryService>();
        builder.Services.AddSingleton<InvoiceService>();
        builder.Services.AddSingleton<CustomerService>();
        builder.Services.AddSingleton<SupplierService>();
        builder.Services.AddSingleton<SalesRepService>();
        builder.Services.AddSingleton<LocationService>();
        builder.Services.AddTransient<AuthService>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<ProductsPage>();
        builder.Services.AddTransient<AddProductPage>();
        builder.Services.AddTransient<EditProductPage>();
        builder.Services.AddTransient<CategoriesPage>();
        builder.Services.AddTransient<InventoryPage>();
        builder.Services.AddTransient<InvoicesPage>();
        builder.Services.AddTransient<CustomersPage>();
        builder.Services.AddTransient<SuppliersPage>();
        builder.Services.AddTransient<SalesRepsTrackingPage>();
        builder.Services.AddTransient<AddSalesRepPage>();

        return builder.Build();
    }
}
