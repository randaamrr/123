using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class AddSalesRepPage : ContentPage
{
    private readonly SalesRepService _salesRepService;

    public AddSalesRepPage(SalesRepService salesRepService)
    {
        InitializeComponent();
        _salesRepService = salesRepService;
    }

    private async void OnBackClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var fullName = FullNameEntry.Text?.Trim();
        var username = UsernameEntry.Text?.Trim();
        var password = PasswordEntry.Text?.Trim();

        if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ErrorLabel.Text = "يرجى ملء جميع الحقول";
            ErrorLabel.IsVisible = true;
            return;
        }

        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;
        ErrorLabel.IsVisible = false;

        bool success = await _salesRepService.AddRepAsync(fullName, username, password);

        LoadingIndicator.IsVisible = false;
        LoadingIndicator.IsRunning = false;

        if (success)
        {
            await DisplayAlert("تم", "تمت إضافة المندوب بنجاح", "حسناً");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            ErrorLabel.Text = "حدث خطأ، تأكد من البيانات وحاول مرة أخرى";
            ErrorLabel.IsVisible = true;
        }
    }
}
