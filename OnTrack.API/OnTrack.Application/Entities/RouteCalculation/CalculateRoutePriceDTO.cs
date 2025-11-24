using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.Entities.RouteCalculation;

public class CalculateRoutePriceDTO
{
    public required Coordinate Origin { get; set; }
    public required Coordinate Destination { get; set; }
    public required long CompanyId { get; set; }
}