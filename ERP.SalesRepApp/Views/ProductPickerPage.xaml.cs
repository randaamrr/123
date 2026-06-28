using ERP.SalesRepApp.Models;
using ERP.SalesRepApp.Services;

namespace ERP.SalesRepApp.Views;

public partial class ProductPickerPage : ContentPage
{
    private readonly ProductService _productService;
    private List<Product> _allProducts = new();

    public event EventHandler<Product>? ProductSelected;

    public ProductPickerPage(ProductService productService)
    {
        InitializeComponent();
        _productService = productService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _allProducts = await _productService.GetActiveProductsAsync();
        ProductsCollectionView.ItemsSource = _allProducts;
    }

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        var query = e.NewTextValue?.Trim().ToLowerInvariant() ?? string.Empty;
        if (string.IsNullOrEmpty(query))
        {
            ProductsCollectionView.ItemsSource = _allProducts;
        }
        else
        {
            ProductsCollectionView.ItemsSource = _allProducts
                .Where(p => p.Name.ToLowerInvariant().Contains(query)
                         || p.SKU.ToLowerInvariant().Contains(query))
                .ToList();
        }
    }

    private async void OnAddProductClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Product product)
        {
            ProductSelected?.Invoke(this, product);
            await Navigation.PopModalAsync();
        }
    }

    private async void OnCloseClicked(object? sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
