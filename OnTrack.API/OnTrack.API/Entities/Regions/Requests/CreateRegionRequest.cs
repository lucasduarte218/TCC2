using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Regions.Requests;

public class CreateRegionRequest
{
    [Required]
    public string Name { get; set; }
    [Required]
    public decimal Value { get; set; }
    public bool IsEnabled { get; set; }
    [Required]
    public string EncodedPolyline { get; set; }
    [Required]
    public string StrokeColor { get; set; }
    [Required]
    public string? FillColor { get; set; }
}
