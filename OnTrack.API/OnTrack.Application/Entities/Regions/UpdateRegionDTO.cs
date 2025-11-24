namespace OnTrack.Application.Entities.Regions;

public class UpdateRegionDTO
{
    public required string Identifier { get; set; }
    public string? Name { get; set; }
    public decimal? Value { get; set; }
    public bool? IsEnabled { get; set; }
    public string? EncodedPolyline { get; set; }
    public string? StrokeColor { get; set; }
    public string? FillColor { get; set; }
}
