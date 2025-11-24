using OnTrack.Application.Entities;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Interfaces.UseCases.Shipments;

public interface ICompleteShipmentUseCase
{
    Task<Result<DeliveryWindowStatus>> ExecuteAsync(long orderId, ShipmentType shipmentType, string? comments, CancellationToken cancellationToken);
}
