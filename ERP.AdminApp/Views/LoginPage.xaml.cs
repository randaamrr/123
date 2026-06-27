using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _authService;

    public LoginPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string username = UsernameEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text?.Trim() ?? string.Empty;

        ErrorLabel.IsVisible = false;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ErrorLabel.Text = "من فضلك أدخل اسم المستخدم وكلمة المرور";
            ErrorLabel.IsVisible = true;
            return;
        }

        LoginButton.IsEnabled = false;
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;

        var result = await _authService.LoginAsync(username, password);

        LoadingIndicator.IsVisible = false;
        LoadingIndicator.IsRunning = false;
        LoginButton.IsEnabled = true;

        if (result.Success)
        {
            Preferences.Set("AuthToken", result.Token);
            Preferences.Set("UserRole", result.Role);

            await Shell.Current.GoToAsync("//MainPage");
        }
        else
        {
            ErrorLabel.Text = result.Message;
            ErrorLabel.IsVisible = true;
        }
    }
}
