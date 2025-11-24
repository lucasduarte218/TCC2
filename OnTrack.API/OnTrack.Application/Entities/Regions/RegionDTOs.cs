namespace OnTrack.Application.Entities.Regions;

public class RegionDTO
{
    public required string Identifier { get; set; }
    public required string Name { get; set; }
    public decimal Value { get; set; }
    public bool IsEnabled { get; set; }
    public required string EncodedPolyline { get; set; }
    public required string StrokeColor { get; set; }
    public string? FillColor { get; set; }
}