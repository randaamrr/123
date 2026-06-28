namespace ERP.AdminApp.Models;

public class RepLocation
{
    public int      RepId     { get; set; }
    public string   RepName   { get; set; } = string.Empty;
    public double   Latitude  { get; set; }
    public double   Longitude { get; set; }
    public DateTime LastSeen  { get; set; }

    public string LastSeenText =>
        (DateTime.UtcNow - LastSeen).TotalMinutes < 2  ? "🟢 الآن" :
        (DateTime.UtcNow - LastSeen).TotalMinutes < 30 ? $"🟡 {(int)(DateTime.UtcNow - LastSeen).TotalMinutes} دقيقة" :
                                                          $"🔴 {LastSeen:hh:mm tt}";

    public string MapsUrl =>
        $"https://www.google.com/maps?q={Latitude},{Longitude}";
}
