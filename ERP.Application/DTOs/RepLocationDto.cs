namespace ERP.Application.DTOs;

public class RepLocationDto
{
    public int    RepId     { get; set; }
    public string RepName   { get; set; } = string.Empty;
    public double Latitude  { get; set; }
    public double Longitude { get; set; }
    public DateTime LastSeen { get; set; }
}

public class SendLocationDto
{
    public double Latitude  { get; set; }
    public double Longitude { get; set; }
}

public class CheckProximityDto
{
    public double RepLatitude   { get; set; }
    public double RepLongitude  { get; set; }
    public int    CustomerId    { get; set; }
}

public class ProximityResultDto
{
    public bool   IsNearby      { get; set; }
    public double DistanceMeters { get; set; }
    public bool   GpsOverride   { get; set; } // المدير فتحها يدوي
}
