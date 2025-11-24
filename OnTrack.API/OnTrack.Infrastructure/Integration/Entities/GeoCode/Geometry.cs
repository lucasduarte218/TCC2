using System.Text.Json.Serialization;

namespace OnTrack.Infrastructure.Integration.Entities.GeoCode;

public class Geometry
{
    [JsonPropertyName("bounds")]
    public Bounds? Bounds { get; set; }

    [JsonPropertyName("location")]
    public required Location Location { get; set; }

    [JsonPropertyName("location_type")]
    public string? LocationType { get; set; }

    [JsonPropertyName("viewport")]
    public Viewport? Viewport { get; set; }
}
