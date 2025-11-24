using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Financial;
using OnTrack.Application.Entities.Queries;

namespace OnTrack.Application.Interfaces.UseCases.Financial;

public interface IQueryCompanyBalanceUseCase
{
    Task<Result<GetItemsQueryResultDTO<QueryCompanyBalanceResultDTO>>> ExecuteAsync(QueryCompanyBalanceDTO queryCompanyBalanceDTO, CancellationToken cancellationToken);
}