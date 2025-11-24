namespace OnTrack.Infrastructure.Integration.Settings;

public class GoogleMapSettings
{
    public required string ApiKey { get; init; }
    public required string ComputeRouteEndpoint { get; init; }
    public required string GeocodeEndpoint { get; init; }
}