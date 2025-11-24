using OnTrack.Application.Entities;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Interfaces.UseCases.Shipments;

public interface IStartShipmentUseCase
{
    Task<Result> ExecuteAsync(long orderId, ShipmentType shipmentType, CancellationToken cancellationToken);
}