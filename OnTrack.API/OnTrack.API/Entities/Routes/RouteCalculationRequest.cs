using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Routes;

public class RouteCalculationRequest
{
    [Required]
    public required RouteCalculationPoint Origin { get; set; }
    [Required]
    public required RouteCalculationPoint Destination { get; set; }
}