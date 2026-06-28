namespace ERP.Domain.Entities;

public class RepLocationLog
{
    public int      Id        { get; set; }
    public int      RepId     { get; set; }
    public User     Rep       { get; set; } = null!;
    public double   Latitude  { get; set; }
    public double   Longitude { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
