using CommunityToolkit.Mvvm.ComponentModel;

namespace ERP.SalesRepApp.Models;

public partial class CartItem : ObservableObject
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal AvailableQty { get; set; }

    [ObservableProperty]
    private decimal _quantity = 1;

    public decimal Total => Quantity * UnitPrice;

    partial void OnQuantityChanged(decimal value)
    {
        OnPropertyChanged(nameof(Total));
    }
}
