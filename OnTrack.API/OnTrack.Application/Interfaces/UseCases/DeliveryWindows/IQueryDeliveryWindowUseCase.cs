using OnTrack.Application.Entities;
using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Entities.Queries;

namespace OnTrack.Application.Interfaces.UseCases.DeliveryWindows;

public interface IQueryDeliveryWindowUseCase
{
    Task<Result<GetItemsQueryResultDTO<QueryDeliveryWindowsResultDTO>>> ExecuteAsync(QueryDeliveryWindowsDTO queryDeliveryWindowsDTO, CancellationToken cancellationToken);
}