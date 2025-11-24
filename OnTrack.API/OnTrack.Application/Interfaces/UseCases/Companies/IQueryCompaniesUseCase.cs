using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Queries;

namespace OnTrack.Application.Interfaces.UseCases.Companies;

public interface IQueryCompaniesUseCase
{
    Task<Result<GetItemsQueryResultDTO<GetCompanyResultDTO>>> ExecuteAsync(QueryCompaniesDTO queryCompaniesDTO, CancellationToken cancellationToken);
}