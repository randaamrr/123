using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

[QueryProperty(nameof(ProductId), "productId")]
public partial class EditProductPage : ContentPage
{
    private readonly ProductService  _productService;
    private readonly CategoryService _categoryService;
    private int _productId;

    public int ProductId
    {
        get => _productId;
        set
        {
            _productId = value;
            MainThread.BeginInvokeOnMainThread(async () => await LoadProductDataAsync());
        }
    }

    public EditProductPage(ProductService productService, CategoryService categoryService)
    {
        InitializeComponent();
        _productService  = productService;
        _categoryService = categoryService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCategoriesAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        CategoryPicker.ItemsSource = categories;

        if (_productId > 0)
            await LoadProductDataAsync();
    }

    private async Task LoadProductDataAsync()
    {
        var products = await _productService.GetAllProductsAsync();
        var product  = products.FirstOrDefault(p => p.Id == _productId);
        if (product == null) return;

        SkuEntry.Text            = product.SKU;
        NameEntry.Text           = product.Name;
        SafeStockEntry.Text      = product.SafeStockQty.ToString();
        BasePriceEntry.Text      = product.BasePrice.ToString();
        PurchasePriceEntry.Text  = product.PurchasePrice.ToString();
        IsActiveSwitch.IsToggled = product.IsActive;

        if (CategoryPicker.ItemsSource is List<Category> categories)
        {
            CategoryPicker.SelectedItem =
                categories.FirstOrDefault(c => c.Id == product.CategoryId);
        }
    }

    private async void OnAddCategoryClicked(object sender, EventArgs e)
    {
        string result = await DisplayPromptAsync(
            "تصنيف جديد", "أدخل اسم التصنيف الجديد:",
            "إضافة", "إلغاء", placeholder: "مثال: مستلزمات");

        if (string.IsNullOrWhiteSpace(result)) return;

        bool success = await _categoryService.AddCategoryAsync(new CreateCategoryRequest(result.Trim()));
        if (success)
        {
            await LoadCategoriesAsync();
            await DisplayAlert("تم", "تم إضافة التصنيف", "حسناً");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        string sku  = SkuEntry.Text?.Trim()  ?? string.Empty;
        string name = NameEntry.Text?.Trim()  ?? string.Empty;

        if (CategoryPicker.SelectedItem is not Category selectedCategory)
        {
            ErrorLabel.Text    = "من فضلك اختر تصنيفاً";
            ErrorLabel.IsVisible = true;
            return;
        }

        if (string.IsNullOrEmpty(sku) || string.IsNullOrEmpty(name))
        {
            ErrorLabel.Text    = "من فضلك أكمل كل الحقول المطلوبة";
            ErrorLabel.IsVisible = true;
            return;
        }

        if (!decimal.TryParse(SafeStockEntry.Text, out decimal safeStock) ||
            !decimal.TryParse(BasePriceEntry.Text, out decimal basePrice) ||
            !decimal.TryParse(PurchasePriceEntry.Text, out decimal purchasePrice))
        {
            ErrorLabel.Text    = "من فضلك أدخل أرقام صحيحة في الحقول الرقمية";
            ErrorLabel.IsVisible = true;
            return;
        }

        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;

        var request = new UpdateProductRequest(
            sku, name, selectedCategory.Id,
            safeStock, basePrice, purchasePrice,
            IsActiveSwitch.IsToggled);

        bool success = await _productService.UpdateProductAsync(_productId, request, selectedCategory.Name);

        LoadingIndicator.IsVisible = false;
        LoadingIndicator.IsRunning = false;

        if (success)
        {
            await DisplayAlert("تم", "تم حفظ التعديلات بنجاح", "حسناً");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            ErrorLabel.Text    = "حدث خطأ أثناء الحفظ";
            ErrorLabel.IsVisible = true;
        }
    }
}
