using System.Text.Json.Serialization;

namespace OnTrack.Infrastructure.Integration.Entities.GeoCode;

public class GeocodeResponse
{
    [JsonPropertyName("results")]
    public required GeocodeResult[] Results { get; set; }

    [JsonPropertyName("status")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GeocodeStatus Status { get; set; }
}
