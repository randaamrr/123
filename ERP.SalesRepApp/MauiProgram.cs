using Microsoft.Extensions.Logging;
using ERP.SalesRepApp.Services;
using ERP.SalesRepApp.Views;

namespace ERP.SalesRepApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// ─── Services ────────────────────────────────────────────────
		builder.Services.AddSingleton<AuthService>();
		builder.Services.AddSingleton<CustomerService>();
		builder.Services.AddSingleton<ProductService>();
		builder.Services.AddSingleton<InvoiceService>();

		// ─── Views ───────────────────────────────────────────────────
		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<CustomersPage>();
		builder.Services.AddTransient<POSPage>();

		builder.Services.AddSingleton<LocationService>();

        return builder.Build();
	}
}
