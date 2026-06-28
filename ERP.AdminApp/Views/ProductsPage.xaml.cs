using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class ProductsPage : ContentPage
{
    private readonly ProductService _productService;

    public ProductsPage(ProductService productService)
    {
        InitializeComponent();
        _productService = productService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        LoadingLabel.IsVisible = true;
        LoadingLabel.IsRunning = true;
        var products = await _productService.GetAllProductsAsync();
        ProductsCollectionView.ItemsSource = null;
        ProductsCollectionView.ItemsSource = products;
        LoadingLabel.IsVisible = false;
        LoadingLabel.IsRunning = false;
    }

    private async void OnBackClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadProductsAsync();
        RefreshView.IsRefreshing = false;
    }

    private async void OnAddProductClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync(nameof(AddProductPage));

    private async void OnCategoriesClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync(nameof(CategoriesPage));

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Product product)
            await Shell.Current.GoToAsync($"{nameof(EditProductPage)}?productId={product.Id}");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Product product)
        {
            bool confirm = await DisplayAlert("تأكيد الحذف",
                $"هل تريد حذف المنتج '{product.Name}'؟", "حذف", "إلغاء");
            if (!confirm) return;
            bool success = await _productService.DeleteProductAsync(product.Id);
            if (success) await LoadProductsAsync();
            else await DisplayAlert("خطأ", "لم يتم الحذف، حاول مرة أخرى", "حسناً");
        }
    }
}
