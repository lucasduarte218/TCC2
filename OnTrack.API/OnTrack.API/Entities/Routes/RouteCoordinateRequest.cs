namespace OnTrack.API.Entities.Routes;

public class RouteCalculationPoint
{
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Address { get; set; }
    public bool IncludeAddress { get; set; } = false;
}