namespace OnTrack.Application.Entities.Regions;

public class CreateRegionDTO
{
    public required string Name { get; set; }
    public decimal Value { get; set; }
    public bool IsEnabled { get; set; } = true;
    public required string EncodedPolyline { get; set; }
    public required string StrokeColor { get; set; }
    public required string FillColor { get; set; }
}
