namespace ERP.AdminApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(Views.ProductsPage),          typeof(Views.ProductsPage));
        Routing.RegisterRoute(nameof(Views.AddProductPage),        typeof(Views.AddProductPage));
        Routing.RegisterRoute(nameof(Views.EditProductPage),       typeof(Views.EditProductPage));
        Routing.RegisterRoute(nameof(Views.CategoriesPage),        typeof(Views.CategoriesPage));
        Routing.RegisterRoute(nameof(Views.InventoryPage),         typeof(Views.InventoryPage));
        Routing.RegisterRoute(nameof(Views.InvoicesPage),          typeof(Views.InvoicesPage));
        Routing.RegisterRoute(nameof(Views.CustomersPage),         typeof(Views.CustomersPage));
        Routing.RegisterRoute(nameof(Views.SuppliersPage),         typeof(Views.SuppliersPage));
        Routing.RegisterRoute(nameof(Views.SalesRepsTrackingPage), typeof(Views.SalesRepsTrackingPage));
        Routing.RegisterRoute(nameof(Views.AddSalesRepPage),       typeof(Views.AddSalesRepPage));
    }
}
