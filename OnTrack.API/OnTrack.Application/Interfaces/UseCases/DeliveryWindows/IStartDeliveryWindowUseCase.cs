using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;

namespace OnTrack.Application.Interfaces.UseCases.DeliveryWindows;

public interface IStartDeliveryWindowUseCase
{
    Task<Result> ExecuteAsync(long deliveryWindowId, CancellationToken cancellationToken);
}