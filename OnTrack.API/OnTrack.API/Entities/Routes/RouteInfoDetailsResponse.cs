namespace OnTrack.API.Entities.Routes;

public class RouteInfoDetailsResponse
{
    public required int DistanceInMeters { get; set; }
    public required TimeSpan Duration { get; set; }
    public required string EncodedPolyline { get; set; }
    public required DateTimeOffset CalculatedAt { get; set; }
    public required decimal Price { get; set; }
}