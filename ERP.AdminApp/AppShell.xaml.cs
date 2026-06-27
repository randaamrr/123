namespace ERP.AdminApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // ⚠️ ملحوظة: LoginPage و DashboardPage متسجلين أصلاً كـ ShellContent
        // في AppShell.xaml (Route="LoginPage" و Route="MainPage")،
        // فمحتاجين نسجل هنا بس الصفحات اللي مش ShellContent.
        Routing.RegisterRoute(nameof(Views.ProductsPage),          typeof(Views.ProductsPage));
        Routing.RegisterRoute(nameof(Views.AddProductPage),        typeof(Views.AddProductPage));
        Routing.RegisterRoute(nameof(Views.EditProductPage),       typeof(Views.EditProductPage));
        Routing.RegisterRoute(nameof(Views.CategoriesPage),        typeof(Views.CategoriesPage));
        Routing.RegisterRoute(nameof(Views.InventoryPage),         typeof(Views.InventoryPage));
        Routing.RegisterRoute(nameof(Views.InvoicesPage),          typeof(Views.InvoicesPage));
        Routing.RegisterRoute(nameof(Views.CustomersPage),         typeof(Views.CustomersPage));
        Routing.RegisterRoute(nameof(Views.SalesRepsTrackingPage), typeof(Views.SalesRepsTrackingPage));
    }
}

