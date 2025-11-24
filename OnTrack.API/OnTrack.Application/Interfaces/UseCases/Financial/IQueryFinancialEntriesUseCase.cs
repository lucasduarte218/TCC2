using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Entities.Queries;

namespace OnTrack.Application.Interfaces.UseCases.Financial;

public interface IQueryFinancialEntriesUseCase
{
    Task<Result<GetItemsQueryResultDTO<QueryFinancialEntriesResultDTO>>> ExecuteAsync(QueryFinancialEntriesDTO queryFinancialEntriesDTO, CancellationToken cancellationToken);
}