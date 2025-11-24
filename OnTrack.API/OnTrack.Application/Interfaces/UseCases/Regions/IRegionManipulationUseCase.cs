using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Regions;

namespace OnTrack.Application.Interfaces.UseCases.Regions;

public interface IRegionManipulationUseCase
{
    Task<Result<RegionManipulationResultDTO>> ExecuteAsync(RegionManipulationDTO manipulationDTO, CancellationToken cancellationToken);
}