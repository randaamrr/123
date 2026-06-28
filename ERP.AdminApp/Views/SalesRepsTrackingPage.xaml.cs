using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class SalesRepsTrackingPage : ContentPage
{
    private readonly LocationService _locationService;
    private readonly SalesRepService _salesRepService;

    public SalesRepsTrackingPage(LocationService locationService, SalesRepService salesRepService)
    {
        InitializeComponent();
        _locationService = locationService;
        _salesRepService = salesRepService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//MainPage");

    private async Task LoadAsync()
    {
        LoadingLabel.IsVisible = true;

        var locations = await _locationService.GetAllRepsLocationsAsync();

        if (locations.Any())
        {
            RepsCollectionView.ItemsSource = null;
            RepsCollectionView.ItemsSource = locations;
        }
        else
        {
            // لو مفيش مواقع لسه، جيب بيانات المناديب الأساسية
            var reps = await _salesRepService.GetAllRepsAsync();
            RepsCollectionView.ItemsSource = null;
            RepsCollectionView.ItemsSource = reps.Select(r => new RepLocation
            {
                RepId    = r.Id,
                RepName  = r.Name,
                Latitude = 0,
                Longitude= 0,
                LastSeen = DateTime.MinValue
            }).ToList();
        }

        LoadingLabel.IsVisible = false;
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadAsync();
        RefreshView.IsRefreshing = false;
    }

    private async void OnOpenMapClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is RepLocation rep)
        {
            if (rep.Latitude == 0 && rep.Longitude == 0)
            {
                await DisplayAlertAsync("تنبيه", "المندوب لم يبعت موقعه بعد", "حسناً");
                return;
            }

            var url = $"https://www.google.com/maps?q={rep.Latitude},{rep.Longitude}";
            try
            {
                // شغّال على Windows و Android
                await Browser.OpenAsync(url, BrowserLaunchMode.SystemPreferred);
            }
            catch
            {
                await DisplayAlertAsync("خطأ", "تعذّر فتح الخريطة", "حسناً");
            }
        }
    }
}
