namespace ERP.AdminApp.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();

        string role = Preferences.Get("UserRole", "غير معروف");
        WelcomeLabel.Text = $"مرحباً، الصلاحية: {role}";
    }

    private async void OnProductsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ProductsPage));
    }

    private async void OnInventoryClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(InventoryPage));
    }

    private async void OnInvoicesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(InvoicesPage));
    }

    private async void OnCustomersClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CustomersPage));
    }

    private async void OnSuppliersClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SuppliersPage));
    }

    private async void OnSalesRepsTrackingClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SalesRepsTrackingPage));
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        Preferences.Clear();
        await Shell.Current.GoToAsync("//LoginPage");
    }
}