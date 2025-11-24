namespace OnTrack.Application.Entities.RouteCalculation;

public class RouteCalculationResult
{
    public bool IsSuccess { get; init; }
    public int? DistanceInMeters { get; init; }
    public TimeSpan? Duration { get; init; }
    public string? EncodedPolyline { get; init; }
    public RouteCalculationAddress? Origin { get; init; }
    public RouteCalculationAddress? Destination { get; init; }
}