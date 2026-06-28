using ERP.SalesRepApp.Views;

namespace ERP.SalesRepApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("POSPage", typeof(POSPage));
	}
}
