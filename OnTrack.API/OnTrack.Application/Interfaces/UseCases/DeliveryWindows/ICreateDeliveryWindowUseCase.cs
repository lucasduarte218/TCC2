using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;

namespace OnTrack.Application.Interfaces.UseCases.DeliveryWindows;

public interface ICreateDeliveryWindowUseCase
{
    Task<Result<CreateDeliveryWindowResultDTO>> ExecuteAsync(CreateDeliveryWindowDTO createDeliveryWindowDTO, CancellationToken cancellationToken);
}