using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Regions.Requests;

public class UpdateRegionRequest
{
    [Required]
    public required string Identifier { get; set; }
    public string? Name { get; set; }
    public decimal? Value { get; set; }
    public bool? IsEnabled { get; set; }
    public string? EncodedPolyline { get; set; }
    public string? StrokeColor { get; set; }
    public string? FillColor { get; set; }
}
