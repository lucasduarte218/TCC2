using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Orders;

namespace OnTrack.Application.Interfaces.UseCases.Orders;

public interface ICreateOrderUseCase
{
    Task<Result<CreateStandardOrderResultDTO>> ExecuteAsync(CreateStandardOrderDTO createStandardOrderDTO, CancellationToken cancellationToken);
}