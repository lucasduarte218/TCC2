using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.DeliveryWindows;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.DeliveryWindows;

public class StartDeliveryWindowUseCase(IDataContext dataContext, IUserContextService userContextService) : IStartDeliveryWindowUseCase
{
    public async Task<Result> ExecuteAsync(long deliveryWindowId, CancellationToken cancellationToken)
    {
        DeliveryWindow? deliveryWindow = await dataContext.Get<DeliveryWindow>()
                                                          .Where(dw => dw.DeletedAt == null)
                                                          .Where(dw => dw.DeliveryWindowId == deliveryWindowId)
                                                          .Include(dw => dw.Shipments)
                                                          .FirstOrDefaultAsync(cancellationToken);

        if (deliveryWindow is null)
            return Result.Failure("DeliveryWindow não encontrada.", ResultErrorType.NotFound);

        UserContext userContext = userContextService.GetUserContext();

        if (deliveryWindow.CourierUserId != userContext.UserId)
            return Result.Failure("Somente o entregador responsável pode iniciar a entrega.", ResultErrorType.Unauthorized);

        if (deliveryWindow.Shipments.Count == 0)
            return Result.Failure("A DeliveryWindow deve conter pelo menos um pedido antes de iniciar.", ResultErrorType.BusinessError);

        if (deliveryWindow.Status is DeliveryWindowStatus.Completed or DeliveryWindowStatus.InProgress)
            return Result.Failure("Não é possível iniciar uma DeliveryWindow inicada ou já finalizada.", ResultErrorType.BusinessError);

        deliveryWindow.Status = DeliveryWindowStatus.InProgress;

        await dataContext.SaveChangesAsync(cancellationToken);

        return Result.Success("Rota iniciada com sucesso");
    }
}