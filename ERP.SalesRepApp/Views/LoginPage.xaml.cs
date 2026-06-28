using ERP.SalesRepApp.Services;

namespace ERP.SalesRepApp.Views;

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
            ErrorLabel.Text = "Please enter username and password";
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

        if (!result.Success)
        {
            ErrorLabel.Text = result.Message;
            ErrorLabel.IsVisible = true;
            return;
        }

        if (result.Role != "SalesRep")
        {
            ErrorLabel.Text = "This account is not for sales representatives";
            ErrorLabel.IsVisible = true;
            return;
        }

        Preferences.Set("AuthToken", result.Token);
        Preferences.Set("UserRole", result.Role);

        var userId = _authService.ExtractUserIdFromToken(result.Token);
        if (!string.IsNullOrEmpty(userId))
            Preferences.Set("UserId", userId);

        await Shell.Current.GoToAsync("//CustomersPage");
    }
}
