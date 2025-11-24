using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Orders;
using OnTrack.Application.Entities.Queries;

namespace OnTrack.Application.Interfaces.UseCases.Orders;

public interface IQueryOrdersUseCase
{
    Task<Result<GetItemsQueryResultDTO<GetOrderResultDTO>>> ExecuteAsync(QueryOrdersDTO queryOrdersDTO, CancellationToken cancellationToken);
}