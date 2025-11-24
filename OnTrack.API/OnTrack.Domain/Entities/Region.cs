using OnTrack.Domain.Common;

namespace OnTrack.Domain.Entities;

public class Region : EntityBase
{
    public long RegionId { get; set; }
    public string Identifier { get; set; }
    public string Name { get; set; }
    public decimal Value { get; set; }
    public bool IsEnabled { get; set; } = true;
    public string EncodedPolyline { get; set; }
    public string StrokeColor { get; set; }
    public string FillColor { get; set; }
}