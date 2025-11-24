using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Application.Interfaces.UseCases.Shipments;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Shipments;

public class CompleteShipmentUseCase(IDataContext dataContext, 
                                   IUserContextService userContextService,
                                   IFinancialService financialService) : ICompleteShipmentUseCase
{
    public async Task<Result<DeliveryWindowStatus>> ExecuteAsync(long orderId, ShipmentType shipmentType, string? comments, CancellationToken cancellationToken)
    {
        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            Shipment? shipment = await dataContext.Get<Shipment>()
                                                  .Where(s => s.OrderId == orderId)
                                                  .Where(s => s.Type == shipmentType)
                                                  .Where(s => s.DeletedAt == null)
                                                  .Where(s => s.Order!.DeletedAt == null)
                                                  .Include(s => s.Order)
                                                  .Include(s => s.DeliveryWindow)
                                                  .FirstOrDefaultAsync(cancellationToken);

            if (shipment is null)
                return Result<DeliveryWindowStatus>.Failure($"Não foi encontrada uma {(shipmentType == ShipmentType.Pickup ? "coleta" : "entrega")} para o pedido {orderId}.", ResultErrorType.NotFound);

            if (shipment.Status != ShipmentStatus.InProgress)
                return Result<DeliveryWindowStatus>.Failure($"Esta {(shipmentType == ShipmentType.Pickup ? "coleta" : "entrega")} não está em progresso para ser completada.", ResultErrorType.BusinessError);

            if (shipment.DeliveryWindow is null)
                return Result<DeliveryWindowStatus>.Failure("Esta entrega não está associada a nenhuma janela de entrega.", ResultErrorType.BusinessError);

            if (shipment.DeliveryWindow.Status != DeliveryWindowStatus.InProgress)
                return Result<DeliveryWindowStatus>.Failure("A janela de entrega associada não está em andamento.", ResultErrorType.BusinessError);

            UserContext userContext = userContextService.GetUserContext();

            if (shipment.DeliveryWindow.CourierUserId != userContext.UserId)
                return Result<DeliveryWindowStatus>.Failure("Somente o entregador responsável pode entregar esta entrega.", ResultErrorType.Unauthorized);

            // Atualizar status do shipment
            shipment.Status = ShipmentStatus.Completed;

            if (!string.IsNullOrWhiteSpace(comments))
            {
                shipment.Comments = comments;
            }

            // Atualizar status da order
            shipment.Order!.Status = shipment.Type == ShipmentType.Pickup
                                    ? OrderStatus.AtWarehouse
                                    : OrderStatus.Delivered;

            OrderStatusHistory orderStatusHistory = new()
            {
                Status = shipment.Order.Status,
                Order = shipment.Order,
            };

            await dataContext.Get<OrderStatusHistory>().AddAsync(orderStatusHistory, cancellationToken);

            // CONFIRMAR ENTRADA FINANCEIRA quando entrega for completada
            if (shipment.Type == ShipmentType.Delivery && shipment.Order.Status == OrderStatus.Delivered)
            {
                // Buscar entrada financeira pendente para este pedido
                FinancialEntry? pendingEntry = await dataContext.Get<FinancialEntry>()
                    .Where(fe => fe.OrderId == orderId && 
                                fe.Status == FinancialEntryStatus.Pending && 
                                fe.DeletedAt == null)
                    .FirstOrDefaultAsync(cancellationToken);

                if (pendingEntry is not null)
                {
                    // Confirmar a entrada financeira - agora impactará o balance
                    Result confirmResult = await financialService.UpdateFinancialEntryStatusAsync(
                        pendingEntry.FinancialEntryId, 
                        FinancialEntryStatus.Confirmed, 
                        cancellationToken);

                    if (!confirmResult.IsSuccess)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return Result<DeliveryWindowStatus>.Failure($"Erro ao confirmar entrada financeira: {confirmResult.Message}", ResultErrorType.BusinessError);
                    }
                }
            }

            // Verificar se todos os shipments foram completados
            bool allShipmentsCompleted = await dataContext.Get<Shipment>()
                                                          .Where(s => s.DeliveryWindowId == shipment.DeliveryWindowId)
                                                          .Where(s => s.ShipmentId != shipment.ShipmentId)
                                                          .Where(s => s.DeletedAt == null)
                                                          .AllAsync(s => s.Status == ShipmentStatus.Completed, cancellationToken);

            if (allShipmentsCompleted)
            {
                shipment.DeliveryWindow.Status = DeliveryWindowStatus.Completed;
            }

            await dataContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            string successMessage = $"{(shipmentType == ShipmentType.Pickup ? "Coleta" : "Entrega")} finalizada com sucesso";

            if (shipment.Type == ShipmentType.Delivery)
            {
                successMessage += " - Entrada financeira confirmada e saldo atualizado";
            }

            if (allShipmentsCompleted)
            {
                successMessage += ". Rota concluída - todos os shipments foram finalizados";
            }

            return Result<DeliveryWindowStatus>.Success(successMessage, shipment.DeliveryWindow.Status);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<DeliveryWindowStatus>.Failure($"Erro interno ao completar shipment: {ex.Message}", ResultErrorType.BusinessError);
        }
    }
}
