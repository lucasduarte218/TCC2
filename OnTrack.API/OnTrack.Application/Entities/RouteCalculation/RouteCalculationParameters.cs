using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.Entities.RouteCalculation;

public class RouteCalculationParameters
{
    public required Coordinate Origin { get; set; }
    public required Coordinate Destination { get; set; }
    public bool IncludeOriginAddress { get; set; }
    public bool IncludeDestinationAddress { get; set; }
}