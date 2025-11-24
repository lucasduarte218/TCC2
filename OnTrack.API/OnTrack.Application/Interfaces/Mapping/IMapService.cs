using OnTrack.Application.Entities.RouteCalculation;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.Interfaces.Mapping;

public interface IMapService
{
    Task<RouteCalculationResult> CalculateRouteAsync(RouteCalculationParameters parameters, CancellationToken cancellationToken);
    Task<RouteCalculationResult> CalculateRouteAsync(string originAddress, string destinationAddress, CancellationToken cancellationToken);
    Task<RouteCalculationAddress[]> GeocodeAsync(string address, CancellationToken cancellationToken);
    Task<RouteCalculationAddress[]> GeocodeAsync(Coordinate point, CancellationToken cancellationToken);
}