using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class InvoicesPage : ContentPage
{
    private readonly InvoiceService _invoiceService;

    public InvoicesPage(InvoiceService invoiceService)
    {
        InitializeComponent();
        _invoiceService = invoiceService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadInvoicesAsync();
    }

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainPage");

    private async Task LoadInvoicesAsync()
    {
        LoadingLabel.IsVisible = true;
        var invoices = await _invoiceService.GetAllInvoicesAsync();
        InvoicesCollectionView.ItemsSource = null;
        InvoicesCollectionView.ItemsSource = invoices;
        LoadingLabel.IsVisible = false;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadInvoicesAsync();
        RefreshView.IsRefreshing = false;
    }

    private async void OnInvoiceSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Invoice invoice) return;
        InvoicesCollectionView.SelectedItem = null;

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"رقم الفاتورة: {invoice.InvoiceNo}");
        sb.AppendLine($"التاريخ: {invoice.Date:dd/MM/yyyy}");
        sb.AppendLine($"العميل: {invoice.CustomerName}");
        sb.AppendLine($"المندوب: {invoice.RepName}");
        sb.AppendLine($"الحالة: {invoice.StatusArabic}");
        if (invoice.Discount > 0)
            sb.AppendLine($"الخصم: {invoice.Discount:0.00} ج.م");
        sb.AppendLine("─────────────────");
        foreach (var item in invoice.Items)
            sb.AppendLine($"• {item.ProductName}  {item.Quantity} × {item.UnitPrice:0.00} = {item.Total:0.00} ج.م");
        sb.AppendLine("─────────────────");
        sb.AppendLine($"الإجمالي: {invoice.NetAmount:0.00} ج.م");

        await DisplayAlert($"تفاصيل {invoice.InvoiceNo}", sb.ToString(), "إغلاق");
    }
}
