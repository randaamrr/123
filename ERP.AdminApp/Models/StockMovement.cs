namespace ERP.AdminApp.Models;

public class StockMovement
{
    public int      Id          { get; set; }
    public int      ProductId   { get; set; }
    public string   ProductName { get; set; } = string.Empty;
    public string   Type        { get; set; } = string.Empty; // "In" أو "Out"
    public decimal  Quantity    { get; set; }
    public string   Note        { get; set; } = string.Empty;
    public DateTime Date        { get; set; }

    public string TypeArabic     => Type == "In" ? "وارد" : "صادر";
    public string TypeColor      => Type == "In" ? "#4CAF50" : "#F44336";
    public string QuantityDisplay=> Type == "In" ? $"+{Quantity}" : $"-{Quantity}";
}
