using OnTrack.Application.Entities;

namespace OnTrack.Application.Interfaces.UseCases.Orders;

public interface IDeleteOrderUseCase
{
    Task<Result> ExecuteAsync(long orderId, CancellationToken cancellationToken);
}