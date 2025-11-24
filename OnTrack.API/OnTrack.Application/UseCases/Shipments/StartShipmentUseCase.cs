using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Shipments;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Shipments;

public class StartShipmentUseCase(IDataContext dataContext, IUserContextService userContextService) : IStartShipmentUseCase
{
    public async Task<Result> ExecuteAsync(long orderId, ShipmentType shipmentType, CancellationToken cancellationToken)
    {
        // Find the shipment associated with this order and shipment type
        Shipment? shipment = await dataContext.Get<Shipment>()
                                              .Where(s => s.OrderId == orderId)
                                              .Where(s => s.Type == shipmentType)
                                              .Where(s => s.DeletedAt == null)
                                              .Where(s => s.Order!.DeletedAt == null)
                                              .Include(s => s.Order)
                                              .Include(s => s.DeliveryWindow)
                                              .FirstOrDefaultAsync(cancellationToken);

        if (shipment is null)
            return Result.Failure($"Não foi encontrada uma {(shipmentType == ShipmentType.Pickup ? "coleta" : "entrega")} para o pedido {orderId}.", ResultErrorType.NotFound);

        if (shipment.Status != ShipmentStatus.Awaiting)
            return Result.Failure($"Esta {(shipmentType == ShipmentType.Pickup ? "coleta" : "entrega")} não está aguardando para ser iniciada.", ResultErrorType.BusinessError);

        if (shipment.DeliveryWindow is null)
            return Result.Failure("Esta entrega não está associada a nenhuma janela de entrega.", ResultErrorType.BusinessError);

        if (shipment.DeliveryWindow.Status != DeliveryWindowStatus.InProgress)
            return Result.Failure("A janela de entrega associada não está em andamento.", ResultErrorType.BusinessError);

        UserContext userContext = userContextService.GetUserContext();

        if (shipment.DeliveryWindow.CourierUserId != userContext.UserId)
            return Result.Failure("Somente o entregador responsável pode iniciar esta entrega.", ResultErrorType.Unauthorized);

        shipment.Status = ShipmentStatus.InProgress;

        await dataContext.SaveChangesAsync(cancellationToken);

        return Result.Success($"{(shipmentType == ShipmentType.Pickup ? "Coleta" : "Entrega")} iniciada com sucesso");
    }
}