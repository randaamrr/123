using ERP.SalesRepApp.Models;
using ERP.SalesRepApp.Services;

namespace ERP.SalesRepApp.Views;

public partial class CustomersPage : ContentPage
{
    private readonly CustomerService _customerService;

    public CustomersPage(CustomerService customerService)
    {
        InitializeComponent();
        _customerService = customerService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCustomersAsync();
    }

    private async Task LoadCustomersAsync()
    {
        LoadingLabel.IsVisible = true;
        var customers = await _customerService.GetAllCustomersAsync();
        CustomersCollectionView.ItemsSource = null;
        CustomersCollectionView.ItemsSource = customers;
        LoadingLabel.IsVisible = false;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadCustomersAsync();
        RefreshView.IsRefreshing = false;
    }

    private async void OnNewInvoiceClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Customer customer)
        {
            await Shell.Current.GoToAsync(
                $"POSPage?CustomerId={customer.Id}&CustomerName={Uri.EscapeDataString(customer.Name)}");
        }
    }

    private async void OnAddCustomerClicked(object sender, EventArgs e)
    {
        string? code = await DisplayPromptAsync("New Customer", "Customer code:",
            "Next", "Cancel", placeholder: "e.g. CUST-001");
        if (string.IsNullOrWhiteSpace(code)) return;

        string? name = await DisplayPromptAsync("New Customer", "Customer name:",
            "Next", "Cancel", placeholder: "e.g. John Store");
        if (string.IsNullOrWhiteSpace(name)) return;

        string? phone = await DisplayPromptAsync("New Customer", "Phone number:",
            "Next", "Cancel", keyboard: Keyboard.Telephone);
        if (string.IsNullOrWhiteSpace(phone)) return;

        string? address = await DisplayPromptAsync("New Customer", "Address:",
            "Next", "Cancel", placeholder: "e.g. Cairo - Nasr City");
        if (string.IsNullOrWhiteSpace(address)) return;

        string? limitStr = await DisplayPromptAsync("New Customer", "Credit limit:",
            "Save", "Cancel", initialValue: "5000", keyboard: Keyboard.Numeric);
        if (!decimal.TryParse(limitStr, out decimal limit)) return;

        var request = new CreateCustomerRequest(code, name, phone, address, limit);
        bool success = await _customerService.AddCustomerAsync(request);

        if (success)
        {
            await DisplayAlert("Done", "Customer added successfully", "OK");
            await LoadCustomersAsync();
        }
        else
        {
            await DisplayAlert("Error", "Failed to add customer", "OK");
        }
    }
}
