using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class SuppliersPage : ContentPage
{
    private readonly SupplierService _supplierService;

    public SuppliersPage(SupplierService supplierService)
    {
        InitializeComponent();
        _supplierService = supplierService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadSuppliersAsync();
    }

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainPage");

    private async Task LoadSuppliersAsync()
    {
        LoadingLabel.IsVisible = true;
        var suppliers = await _supplierService.GetAllSuppliersAsync();
        SuppliersCollectionView.ItemsSource = null;
        SuppliersCollectionView.ItemsSource = suppliers;
        LoadingLabel.IsVisible = false;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadSuppliersAsync();
        RefreshView.IsRefreshing = false;
    }

    private async void OnAddSupplierClicked(object sender, EventArgs e)
    {
        await ShowSupplierDialog(null);
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Supplier supplier)
            await ShowSupplierDialog(supplier);
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Supplier supplier)
        {
            bool confirm = await DisplayAlert(
                "تأكيد الحذف", $"هل تريد حذف المورد '{supplier.Name}'؟",
                "حذف", "إلغاء");
            if (!confirm) return;

            bool success = await _supplierService.DeleteSupplierAsync(supplier.Id);
            if (success)
                await LoadSuppliersAsync();
            else
                await DisplayAlert("خطأ", "لم يتم الحذف", "حسناً");
        }
    }

    private async Task ShowSupplierDialog(Supplier? existing)
    {
        bool isEdit = existing != null;
        string title = isEdit ? "تعديل مورد" : "إضافة مورد جديد";

        string? code = await DisplayPromptAsync(title, "كود المورد:",
            "التالي", "إلغاء",
            initialValue: existing?.Code ?? "",
            placeholder: "مثال: SUP-001");
        if (string.IsNullOrWhiteSpace(code)) return;

        string? name = await DisplayPromptAsync(title, "اسم المورد:",
            "التالي", "إلغاء",
            initialValue: existing?.Name ?? "",
            placeholder: "مثال: شركة الأمل للتوريدات");
        if (string.IsNullOrWhiteSpace(name)) return;

        string? phone = await DisplayPromptAsync(title, "رقم الهاتف:",
            "التالي", "إلغاء",
            initialValue: existing?.Phone ?? "",
            keyboard: Keyboard.Telephone);
        if (string.IsNullOrWhiteSpace(phone)) return;

        string? email = await DisplayPromptAsync(title, "البريد الإلكتروني:",
            "التالي", "إلغاء",
            initialValue: existing?.Email ?? "",
            keyboard: Keyboard.Email,
            placeholder: "مثال: info@supplier.com");

        string? address = await DisplayPromptAsync(title, "العنوان:",
            "التالي", "إلغاء",
            initialValue: existing?.Address ?? "",
            placeholder: "مثال: القاهرة - المنطقة الصناعية");
        if (string.IsNullOrWhiteSpace(address)) return;

        string? contactPerson = await DisplayPromptAsync(title, "اسم جهة الاتصال:",
            "حفظ", "إلغاء",
            initialValue: existing?.ContactPerson ?? "",
            placeholder: "مثال: أحمد محمود");

        var request = new CreateSupplierRequest(
            code, name, phone, email ?? "", address, contactPerson ?? "");

        bool success = isEdit
            ? await _supplierService.UpdateSupplierAsync(existing!.Id, request)
            : await _supplierService.AddSupplierAsync(request);

        if (success)
        {
            await DisplayAlert("تم", isEdit ? "تم تعديل المورد" : "تم إضافة المورد", "حسناً");
            await LoadSuppliersAsync();
        }
        else
        {
            await DisplayAlert("خطأ", "لم تنجح العملية", "حسناً");
        }
    }
}
