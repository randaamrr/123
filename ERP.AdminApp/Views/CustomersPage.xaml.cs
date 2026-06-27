using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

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

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainPage");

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

    private async void OnAddCustomerClicked(object sender, EventArgs e)
    {
        await ShowCustomerDialog(null);
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Customer customer)
            await ShowCustomerDialog(customer);
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Customer customer)
        {
            bool confirm = await DisplayAlert(
                "تأكيد الحذف", $"هل تريد حذف العميل '{customer.Name}'؟",
                "حذف", "إلغاء");
            if (!confirm) return;

            bool success = await _customerService.DeleteCustomerAsync(customer.Id);
            if (success)
                await LoadCustomersAsync();
            else
                await DisplayAlert("خطأ", "لم يتم الحذف", "حسناً");
        }
    }

    private async Task ShowCustomerDialog(Customer? existing)
    {
        bool isEdit = existing != null;
        string title = isEdit ? "تعديل عميل" : "إضافة عميل جديد";

        string? code = await DisplayPromptAsync(title, "كود العميل:",
            "التالي", "إلغاء",
            initialValue: existing?.Code ?? "",
            placeholder: "مثال: CUST-001");
        if (string.IsNullOrWhiteSpace(code)) return;

        string? name = await DisplayPromptAsync(title, "اسم العميل:",
            "التالي", "إلغاء",
            initialValue: existing?.Name ?? "",
            placeholder: "مثال: محمد أحمد");
        if (string.IsNullOrWhiteSpace(name)) return;

        string? phone = await DisplayPromptAsync(title, "رقم الهاتف:",
            "التالي", "إلغاء",
            initialValue: existing?.Phone ?? "",
            keyboard: Keyboard.Telephone);
        if (string.IsNullOrWhiteSpace(phone)) return;

        string? address = await DisplayPromptAsync(title, "العنوان:",
            "التالي", "إلغاء",
            initialValue: existing?.Address ?? "",
            placeholder: "مثال: القاهرة - مدينة نصر");
        if (string.IsNullOrWhiteSpace(address)) return;

        string? limitStr = await DisplayPromptAsync(title, "حد الائتمان:",
            "حفظ", "إلغاء",
            initialValue: existing?.CreditLimit.ToString() ?? "5000",
            keyboard: Keyboard.Numeric);
        if (!decimal.TryParse(limitStr, out decimal limit)) return;

        var request = new CreateCustomerRequest(code, name, phone, address, limit);

        bool success = isEdit
            ? await _customerService.UpdateCustomerAsync(existing!.Id, request)
            : await _customerService.AddCustomerAsync(request);

        if (success)
        {
            await DisplayAlert("تم", isEdit ? "تم تعديل العميل" : "تم إضافة العميل", "حسناً");
            await LoadCustomersAsync();
        }
        else
        {
            await DisplayAlert("خطأ", "لم تنجح العملية", "حسناً");
        }
    }
}
