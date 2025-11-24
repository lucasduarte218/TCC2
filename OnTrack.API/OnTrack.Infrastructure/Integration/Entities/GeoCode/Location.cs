using System.Text.Json.Serialization;

namespace OnTrack.Infrastructure.Integration.Entities.GeoCode;

public class Location
{
    [JsonPropertyName("lat")]
    public required decimal Latitude { get; set; }

    [JsonPropertyName("lng")]
    public required decimal Longitude { get; set; }
}
