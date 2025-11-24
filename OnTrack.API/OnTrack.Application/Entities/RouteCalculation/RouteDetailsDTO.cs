namespace OnTrack.Application.Entities.RouteCalculation;

public class RouteDetailsDTO
{
    public required int DistanceInMeters { get; init; }
    public required TimeSpan Duration { get; init; }
    public required string EncodedPolyline { get; init; }
}