using System.Text.Json.Serialization;

namespace OnTrack.Infrastructure.Integration.Entities.GeoCode;

public class GeocodeResult
{
    [JsonPropertyName("address_components")]
    public required AddressComponent[] AddressComponents { get; set; }

    [JsonPropertyName("formatted_address")]
    public required string FormattedAddress { get; set; }

    [JsonPropertyName("geometry")]
    public required Geometry Geometry { get; set; }

    [JsonPropertyName("place_id")]
    public string? PlaceId { get; set; }

    [JsonPropertyName("types")]
    public required string[] Types { get; set; }
}
