using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Orders;

namespace OnTrack.Application.Interfaces.UseCases.Orders;

public interface IGetOrderUseCase
{
    Task<Result<GetOrderResultDTO>> ExecuteAsync(long orderId, CancellationToken cancellationToken);
}