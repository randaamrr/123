namespace ERP.AdminApp.Models;

public class SalesRep
{
    public int     Id           { get; set; }
    public string  Name         { get; set; } = string.Empty;
    public string  Phone        { get; set; } = string.Empty;
    public string  LastLocation { get; set; } = string.Empty;
    public DateTime? LastSeen   { get; set; }
    public decimal TodaySales   { get; set; }
    public int     InvoiceCount { get; set; }

    public string LastSeenText =>
        LastSeen == null ? "غير معروف" :
        LastSeen.Value.ToString("hh:mm tt - dd/MM/yyyy");

    public string OnlineStatus =>
        LastSeen != null && (DateTime.Now - LastSeen.Value).TotalMinutes < 30
            ? "🟢 متصل"
            : "🔴 غير متصل";
}
