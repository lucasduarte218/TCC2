using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;

namespace OnTrack.Application.Interfaces.UseCases.DeliveryWindows;

public interface IGetDeliveryWindowUseCase
{
    Task<Result<GetDeliveryWindowResultDTO>> ExecuteAsync(long deliveryWindowId, CancellationToken cancellationToken);
}