using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class CategoriesPage : ContentPage
{
    private readonly CategoryService _categoryService;

    public CategoriesPage(CategoryService categoryService)
    {
        InitializeComponent();
        _categoryService = categoryService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCategoriesAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        LoadingLabel.IsVisible = true;
        var categories = await _categoryService.GetAllCategoriesAsync();
        CategoriesCollectionView.ItemsSource = null;
        CategoriesCollectionView.ItemsSource = categories;
        LoadingLabel.IsVisible = false;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        string result = await DisplayPromptAsync(
            "تصنيف جديد", "أدخل اسم التصنيف:",
            "إضافة", "إلغاء", placeholder: "مثال: مستلزمات");

        if (string.IsNullOrWhiteSpace(result)) return;

        bool success = await _categoryService.AddCategoryAsync(
            new CreateCategoryRequest(result.Trim()));

        if (success)
            await LoadCategoriesAsync();
        else
            await DisplayAlert("خطأ", "لم يتم الإضافة، حاول مرة أخرى", "حسناً");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Category category)
        {
            bool confirm = await DisplayAlert(
                "تأكيد الحذف",
                $"هل تريد حذف تصنيف '{category.Name}'؟",
                "حذف", "إلغاء");

            if (!confirm) return;

            bool success = await _categoryService.DeleteCategoryAsync(category.Id);

            if (success)
                await LoadCategoriesAsync();
            else
                await DisplayAlert("خطأ", "لم يتم الحذف، حاول مرة أخرى", "حسناً");
        }
    }
}
