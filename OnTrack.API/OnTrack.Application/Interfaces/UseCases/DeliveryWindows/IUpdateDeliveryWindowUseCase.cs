using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;

namespace OnTrack.Application.Interfaces.UseCases.DeliveryWindows;

public interface IUpdateDeliveryWindowUseCase
{
    Task<Result<DeliveryWindowDTO>> ExecuteAsync(UpdateDeliveryWindowDTO updateDTO, CancellationToken cancellationToken);
}