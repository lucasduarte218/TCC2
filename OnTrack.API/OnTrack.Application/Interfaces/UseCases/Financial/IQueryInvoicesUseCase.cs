using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Entities.Queries;

namespace OnTrack.Application.Interfaces.UseCases.Financial;

public interface IQueryInvoicesUseCase
{
    Task<Result<GetItemsQueryResultDTO<QueryInvoicesResultDTO>>> ExecuteAsync(QueryInvoicesDTO queryInvoicesDTO, CancellationToken cancellationToken);
}