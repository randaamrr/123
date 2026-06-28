using System.Collections.ObjectModel;
using ERP.SalesRepApp.Models;
using ERP.SalesRepApp.Services;

namespace ERP.SalesRepApp.Views;

[QueryProperty(nameof(CustomerId), "CustomerId")]
[QueryProperty(nameof(CustomerName), "CustomerName")]
public partial class POSPage : ContentPage
{
    private readonly InvoiceService _invoiceService;
    private readonly ObservableCollection<CartItem> _cartItems = new();

    private int _customerId;
    private string _customerName = string.Empty;

    public int CustomerId
    {
        get => _customerId;
        set
        {
            _customerId = value;
            OnPropertyChanged();
        }
    }

    public string CustomerName
    {
        get => _customerName;
        set
        {
            _customerName = value;
            CustomerLabel.Text = $"Customer: {value}";
            OnPropertyChanged();
        }
    }

    public POSPage(InvoiceService invoiceService)
    {
        InitializeComponent();
        _invoiceService = invoiceService;
        CartCollectionView.ItemsSource = _cartItems;
    }

    public void AddProduct(Product product)
    {
        var existing = _cartItems.FirstOrDefault(c => c.ProductId == product.Id);
        if (existing != null)
        {
            existing.Quantity += 1;
        }
        else
        {
            _cartItems.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                SKU = product.SKU,
                UnitPrice = product.BasePrice,
                AvailableQty = product.CurrentQty,
                Quantity = 1
            });
        }
        RecalculateTotals();
    }

    private void OnQtyChanged(object? sender, EventArgs e)
    {
        RecalculateTotals();
    }

    private void OnDiscountChanged(object? sender, TextChangedEventArgs e)
    {
        RecalculateTotals();
    }

    private void OnRemoveItemClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is CartItem item)
        {
            _cartItems.Remove(item);
            RecalculateTotals();
        }
    }

    private void RecalculateTotals()
    {
        decimal subTotal = _cartItems.Sum(c => c.Total);
        decimal discount = 0;
        if (decimal.TryParse(DiscountEntry.Text, out decimal d))
            discount = d;

        decimal net = subTotal - discount;
        if (net < 0) net = 0;

        SubTotalLabel.Text = $"SubTotal: {subTotal:N2}";
        DiscountLabel.Text = $"Discount: {discount:N2}";
        NetAmountLabel.Text = $"Net: {net:N2}";
    }

    private async void OnAddItemClicked(object? sender, EventArgs e)
    {
        var pickerPage = new ProductPickerPage(
            App.Current!.Handler!.MauiContext!.Services.GetRequiredService<ProductService>());
        pickerPage.ProductSelected += (_, product) =>
        {
            AddProduct(product);
        };
        await Navigation.PushModalAsync(new NavigationPage(pickerPage));
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_cartItems.Count == 0)
        {
            await DisplayAlert("Error", "Add at least one item", "OK");
            return;
        }

        foreach (var item in _cartItems)
        {
            if (item.Quantity <= 0)
            {
                await DisplayAlert("Error", $"Invalid quantity for {item.ProductName}", "OK");
                return;
            }
            if (item.Quantity > item.AvailableQty)
            {
                await DisplayAlert("Error",
                    $"Not enough stock for {item.ProductName}. Available: {item.AvailableQty}", "OK");
                return;
            }
        }

        decimal discount = 0;
        decimal.TryParse(DiscountEntry.Text, out discount);

        var userIdStr = Preferences.Get("UserId", "0");
        int.TryParse(userIdStr, out int salesRepId);

        var request = new CreateInvoiceRequest
        {
            CustomerId = _customerId,
            SalesRepId = salesRepId,
            Discount = discount,
            Notes = NotesEntry.Text ?? string.Empty,
            Items = _cartItems.Select(c => new CreateInvoiceItemRequest
            {
                ProductId = c.ProductId,
                Quantity = c.Quantity,
                UnitPrice = c.UnitPrice
            }).ToList()
        };

        SaveButton.IsEnabled = false;
        SaveButton.Text = "Saving...";

        var result = await _invoiceService.CreateInvoiceAsync(request);

        SaveButton.IsEnabled = true;
        SaveButton.Text = "Save Invoice";

        if (result != null)
        {
            await DisplayAlert("Success",
                $"Invoice {result.InvoiceNo} created successfully!\nTotal: {result.NetAmount:N2}", "OK");
            await Shell.Current.GoToAsync("//CustomersPage");
        }
        else
        {
            await DisplayAlert("Error", "Failed to save invoice. Check your connection.", "OK");
        }
    }
}
