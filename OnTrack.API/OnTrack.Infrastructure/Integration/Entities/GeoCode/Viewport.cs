using System.Text.Json.Serialization;

namespace OnTrack.Infrastructure.Integration.Entities.GeoCode;

public class Viewport
{
    [JsonPropertyName("northeast")]
    public Location? Northeast { get; set; }

    [JsonPropertyName("southwest")]
    public Location? Southwest { get; set; }
}
