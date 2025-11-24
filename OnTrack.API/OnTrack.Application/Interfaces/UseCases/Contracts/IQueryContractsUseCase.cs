using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Application.Entities.Queries;

namespace OnTrack.Application.Interfaces.UseCases.Contracts;

public interface IQueryContractsUseCase
{
    Task<Result<GetItemsQueryResultDTO<GetContractResultDTO>>> ExecuteAsync(QueryContractsDTO queryContractsDTO, CancellationToken cancellationToken);
}