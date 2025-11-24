using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Regions;

namespace OnTrack.Application.Interfaces.UseCases.Regions;

public interface IQueryRegionsUseCase
{
    Task<Result<QueryRegionsResultDTO>> ExecuteAsync(CancellationToken cancellationToken);
}