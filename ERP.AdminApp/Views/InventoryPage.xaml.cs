using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class InventoryPage : ContentPage
{
    private readonly InventoryService _inventoryService;
    private List<InventoryItem> _inventoryItems = new();

    public InventoryPage(InventoryService inventoryService)
    {
        InitializeComponent();
        _inventoryService = inventoryService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // البداية: عرض المخزون الحالي
        await LoadInventoryAsync();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }

    private async void OnShowInventory(object sender, EventArgs e)
    {
        BtnInventory.BackgroundColor      = Color.FromArgb("#2196F3");
        BtnMovements.BackgroundColor      = Color.FromArgb("#9E9E9E");
        BtnAddMovement.IsVisible          = false;
        InventoryCollectionView.IsVisible = true;
        MovementsCollectionView.IsVisible = false;
        await LoadInventoryAsync();
    }

    private async void OnShowMovements(object sender, EventArgs e)
    {
        BtnInventory.BackgroundColor      = Color.FromArgb("#9E9E9E");
        BtnMovements.BackgroundColor      = Color.FromArgb("#2196F3");
        BtnAddMovement.IsVisible          = true;
        InventoryCollectionView.IsVisible = false;
        MovementsCollectionView.IsVisible = true;
        await LoadMovementsAsync();
    }

    private async Task LoadInventoryAsync()
    {
        _inventoryItems = await _inventoryService.GetInventoryAsync();
        InventoryCollectionView.ItemsSource = null;
        InventoryCollectionView.ItemsSource = _inventoryItems;
    }

    private async Task LoadMovementsAsync()
    {
        var movements = await _inventoryService.GetMovementsAsync();
        MovementsCollectionView.ItemsSource = null;
        MovementsCollectionView.ItemsSource = movements;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadInventoryAsync();
        RefreshView.IsRefreshing = false;
    }

    private async void OnAddMovementClicked(object sender, EventArgs e)
    {
        _inventoryItems = await _inventoryService.GetInventoryAsync();
        var productNames = _inventoryItems.Select(i => i.ProductName).ToArray();

        string? productName = await DisplayActionSheet("اختر المنتج", "إلغاء", null, productNames);
        if (string.IsNullOrEmpty(productName) || productName == "إلغاء") return;

        var selectedItem = _inventoryItems.First(i => i.ProductName == productName);

        string? type = await DisplayActionSheet("نوع الحركة", "إلغاء", null, "وارد", "صادر");
        if (string.IsNullOrEmpty(type) || type == "إلغاء") return;

        string? qtyStr = await DisplayPromptAsync("الكمية", $"أدخل الكمية ({type}):",
            "تأكيد", "إلغاء", keyboard: Keyboard.Numeric);
        if (string.IsNullOrEmpty(qtyStr)) return;

        if (!decimal.TryParse(qtyStr, out decimal qty) || qty <= 0)
        {
            await DisplayAlert("خطأ", "أدخل كمية صحيحة", "حسناً");
            return;
        }

        string? note = await DisplayPromptAsync("ملاحظة", "أدخل ملاحظة (اختياري):",
            "حفظ", "إلغاء", placeholder: "مثال: توريد مستودع");

        bool success = await _inventoryService.AddMovementAsync(
            selectedItem.ProductId, type, qty, note ?? "");

        if (success)
        {
            await DisplayAlert("تم", "تم تسجيل الحركة بنجاح", "حسناً");
            await LoadMovementsAsync();
        }
    }
}
