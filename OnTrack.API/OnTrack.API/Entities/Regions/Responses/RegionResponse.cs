namespace OnTrack.API.Entities.Regions.Responses;

public class RegionResponse
{
    public required string Identifier { get; set; }
    public required string Name { get; set; }
    public decimal Value { get; set; }
    public bool IsEnabled { get; set; }
    public required string EncodedPolyline { get; set; }
    public required string StrokeColor { get; set; }
    public string? FillColor { get; set; }
}