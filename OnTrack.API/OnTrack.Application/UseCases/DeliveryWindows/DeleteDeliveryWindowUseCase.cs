using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Interfaces.UseCases.DeliveryWindows;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;

namespace OnTrack.Application.UseCases.DeliveryWindows;

public class DeleteDeliveryWindowUseCase(IDataContext dataContext) : IDeleteDeliveryWindowUseCase
{
    public async Task<Result> ExecuteAsync(long deliveryWindowId, CancellationToken cancellationToken)
    {
        DeliveryWindow? deliveryWindow = await dataContext.Get<DeliveryWindow>()
                                                          .Where(dw => dw.DeliveryWindowId == deliveryWindowId)
                                                          //.Where(dw => dw.DeletedAt == null)
                                                          .FirstOrDefaultAsync(cancellationToken);

        if (deliveryWindow is null)
            return Result.Failure("DeliveryWindow não encontrada.", ResultErrorType.NotFound);

        List<Shipment> shipments = await dataContext.Get<Shipment>()
                                                    .Where(s => s.DeliveryWindowId == deliveryWindowId)
                                                    .ToListAsync(cancellationToken: cancellationToken);

        foreach (Shipment shipment in shipments)
        {
            shipment.DeliveryWindowId = null;
        }

        dataContext.Get<DeliveryWindow>().Remove(deliveryWindow);

        await dataContext.SaveChangesAsync(cancellationToken);

        return Result.Success("Rota deletada com sucesso");
    }
}