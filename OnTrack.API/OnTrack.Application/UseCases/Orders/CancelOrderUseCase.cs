using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Application.Interfaces.UseCases.Orders;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Orders;

public class CancelOrderUseCase(IDataContext dataContext, IUserContextService userContextService, IFinancialService financialService) : ICancelOrderUseCase
{
    public async Task<Result> ExecuteAsync(long orderId, CancellationToken cancellationToken)
    {
        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            UserContext userContext = userContextService.GetUserContext();

            if (userContext.Type == UserType.Courier)
                return Result.Failure("Seu tipo de usuário não têm permissão para cancelar pedidos", ResultErrorType.Unauthorized);

            IDataSet<Order> orderRepository = dataContext.Get<Order>();

            IQueryable<Order> orderQuery = orderRepository.Where(o => o.OrderId == orderId && o.DeletedAt == null);

            if (userContext.Type == UserType.Merchant)
            {
                if (userContext.CompanyId is null)
                    return Result.Failure("Usuário merchant não está associado a nenhuma empresa", ResultErrorType.Unauthorized);
                orderQuery = orderQuery.Where(o => o.CompanyId == userContext.CompanyId);
            }

            var order = await orderQuery.Select(x => new { x.OrderId, x.Status }).FirstOrDefaultAsync(cancellationToken);

            if (order is null)
                return Result.Failure("Pedido não encontrado", ResultErrorType.NotFound);

            if (!StatusAllowsCancellation(order.Status, userContext))
            {
                return Result.Failure($"O status atual do pedido não permite o cancelamento", ResultErrorType.BusinessError);
            }

            Result financialUpdateResult = await CancelEntryAsync(order.OrderId, cancellationToken);

            if (!financialUpdateResult.IsSuccess)
            {
                return financialUpdateResult;
            }

            // Update order status to Canceled instead of setting DeletedAt
            orderRepository.Where(o => o.OrderId == order.OrderId)
                           .ExecuteUpdate(e => e.SetProperty(o => o.Status, OrderStatus.Canceled)
                                              .SetProperty(o => o.UpdatedAt, DateTime.UtcNow)
                                              .SetProperty(o => o.UpdatedByUserId, userContext.UserId));

            // Add entry to OrderStatusHistory
            OrderStatusHistory orderStatusHistory = new()
            {
                Status = OrderStatus.Canceled,
                OrderId = order.OrderId,
            };

            await dataContext.Get<OrderStatusHistory>().AddAsync(orderStatusHistory, cancellationToken);
            await dataContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success("Pedido cancelado com sucesso");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<Result> CancelEntryAsync(long orderId, CancellationToken cancellationToken)
    {
        IDataSet<FinancialEntry> financialEntries = dataContext.Get<FinancialEntry>();

        var entriesId = await financialEntries.Where(e => e.OrderId == orderId && e.DeletedAt == null)
                                              .Where(e => e.Status == FinancialEntryStatus.Pending || e.Status == FinancialEntryStatus.Confirmed)
                                              .Select(x => x.FinancialEntryId)
                                              .ToListAsync(cancellationToken);

        foreach (var entryId in entriesId)
        {
            Result updateResult = await financialService.UpdateFinancialEntryStatusAsync(entryId, FinancialEntryStatus.Cancelled, cancellationToken);

            if (!updateResult.IsSuccess)
            {
                return Result.Failure($"Falha ao cancelar entrada financeira associada ao pedido com ID {entryId}", ResultErrorType.BusinessError);
            }
        }

        return Result.Success("");
    }

    private static bool StatusAllowsCancellation(OrderStatus status, UserContext userContext)
    {
        return status switch
        {
            OrderStatus.Created => true,
            OrderStatus.Confirmed => true,
            OrderStatus.AwaitingPickup => userContext.Type is UserType.Root or UserType.Admin or UserType.Operator,
            OrderStatus.PickedUp => userContext.Type is UserType.Root or UserType.Admin,
            OrderStatus.AtWarehouse => userContext.Type is UserType.Root or UserType.Admin,
            OrderStatus.InTransitToCustomer => userContext.Type is UserType.Root or UserType.Admin,
            _ => false,
        };
    }
}