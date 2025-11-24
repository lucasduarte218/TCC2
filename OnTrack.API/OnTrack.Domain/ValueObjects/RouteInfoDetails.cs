namespace OnTrack.Domain.ValueObjects;

public record RouteInfoDetails
{
    public int DistanceInMeters { get; set; }
    public int DurationInSeconds { get; set; }
    public string EncodedPolyline { get; set; }
    public DateTimeOffset CalculatedAt { get; set; }
    public decimal Price { get; set; }
}