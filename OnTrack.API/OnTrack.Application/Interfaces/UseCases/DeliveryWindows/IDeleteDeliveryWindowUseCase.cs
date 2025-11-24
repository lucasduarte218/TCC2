using OnTrack.Application.Entities;

namespace OnTrack.Application.Interfaces.UseCases.DeliveryWindows;

public interface IDeleteDeliveryWindowUseCase
{
    Task<Result> ExecuteAsync(long deliveryWindowId, CancellationToken cancellationToken);
}