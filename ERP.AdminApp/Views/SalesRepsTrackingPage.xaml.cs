using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class SalesRepsTrackingPage : ContentPage
{
    private readonly SalesRepService _salesRepService;

    public SalesRepsTrackingPage(SalesRepService salesRepService)
    {
        InitializeComponent();
        _salesRepService = salesRepService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadRepsAsync();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }

    private async Task LoadRepsAsync()
    {
        LoadingLabel.IsVisible = true;
        var reps = await _salesRepService.GetAllRepsAsync();
        RepsCollectionView.ItemsSource = null;
        RepsCollectionView.ItemsSource = reps;
        LoadingLabel.IsVisible = false;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadRepsAsync();
        RefreshView.IsRefreshing = false;
    }
}
