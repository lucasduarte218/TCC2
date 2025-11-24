namespace OnTrack.Infrastructure.Integration.Entities;

public class GoogleMapRequestRoute
{
    public int DistanceMeters { get; set; }
    public string? Duration { get; set; }
    public GoogleMapRequestPolyline? Polyline { get; set; }
}
