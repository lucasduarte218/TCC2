namespace OnTrack.Infrastructure.Integration.Entities;

public record GoogleMapsRequestResult
{
    public GoogleMapRequestRoute[]? Routes { get; set; }
}
