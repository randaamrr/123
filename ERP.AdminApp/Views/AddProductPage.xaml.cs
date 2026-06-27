using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class AddProductPage : ContentPage
{
    private readonly ProductService  _productService;
    private readonly CategoryService _categoryService;

    public AddProductPage(ProductService productService, CategoryService categoryService)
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
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }

    // إضافة تصنيف جديد من غير ما تروح لشاشة التصنيفات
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

        var request = new CreateProductRequest(
            sku, name, selectedCategory.Id, safeStock, basePrice, purchasePrice);

        bool success = await _productService.AddProductAsync(request, selectedCategory.Name);

        LoadingIndicator.IsVisible = false;
        LoadingIndicator.IsRunning = false;

        if (success)
        {
            await DisplayAlert("تم", "تم إضافة المنتج بنجاح", "حسناً");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            ErrorLabel.Text    = "حدث خطأ أثناء إضافة المنتج";
            ErrorLabel.IsVisible = true;
        }
    }
}
