using System.Text.Json.Serialization;

namespace OnTrack.Infrastructure.Integration.Entities.GeoCode;

public class AddressComponent
{
    [JsonPropertyName("long_name")]
    public required string LongName { get; set; }

    [JsonPropertyName("short_name")]
    public string? ShortName { get; set; }

    [JsonPropertyName("types")]
    public required string[] Types { get; set; }
}
