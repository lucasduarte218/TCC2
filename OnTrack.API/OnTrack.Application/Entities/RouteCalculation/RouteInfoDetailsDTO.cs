namespace OnTrack.Application.Entities.RouteCalculation;

public class RouteInfoDetailsDTO
{
    public int DistanceInMeters { get; set; }
    public TimeSpan Duration { get; set; }
    public string EncodedPolyline { get; set; }
    public DateTimeOffset CalculatedAt { get; set; }
    public decimal Price { get; set; }
}