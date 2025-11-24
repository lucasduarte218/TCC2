using OnTrack.Application.Entities.Address;

namespace OnTrack.API.Entities.Routes;

public class RouteCalculationResponse
{
    public required int DistanceInMeters { get; init; }
    public required TimeSpan Duration { get; init; }
    public required string EncodedPolyline { get; init; }
    public required AddressDTO Origin { get; set; }
    public required AddressDTO Destination { get; set; }
}