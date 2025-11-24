using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Regions;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Regions;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Regions;

public class RegionManipulationUseCase(IDataContext dataContext, IUserContextService userContextService) : IRegionManipulationUseCase
{
    private readonly UserContext _userContext = userContextService.GetUserContext();

    public async Task<Result<RegionManipulationResultDTO>> ExecuteAsync(RegionManipulationDTO manipulationDTO, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(manipulationDTO);

        if (!AllowedToManageRegions())
        {
            return Result<RegionManipulationResultDTO>.Failure("Você não tem permissão para executar essa ação", ResultErrorType.Unauthorized);
        }

        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);
        try
        {
            IDataSet<Region> regions = dataContext.Get<Region>();
            int createdCount = 0;
            int updatedCount = 0;
            int deletedCount = 0;

            // Process creations
            foreach (CreateRegionDTO createDTO in manipulationDTO.ToCreate)
            {
                Region region = new()
                {
                    Identifier = Guid.NewGuid().ToString(),
                    Name = createDTO.Name,
                    Value = createDTO.Value,
                    IsEnabled = createDTO.IsEnabled,
                    EncodedPolyline = createDTO.EncodedPolyline,
                    StrokeColor = createDTO.StrokeColor,
                    FillColor = createDTO.FillColor
                };

                await regions.AddAsync(region, cancellationToken);
                createdCount++;
            }

            List<Region> existingRegionsToUpdate = [];

            if (manipulationDTO.ToUpdate.Count > 0)
            {
                existingRegionsToUpdate = await regions.Where(r => manipulationDTO.ToUpdate.Select(u => u.Identifier).Contains(r.Identifier))
                                                 .Where(r => r.DeletedAt == null)
                                                 .ToListAsync(cancellationToken);
            }

            // join
            var regionsToUpdate = from existingRegion in existingRegionsToUpdate
                                  join regionUpdateDTO in manipulationDTO.ToUpdate on existingRegion.Identifier equals regionUpdateDTO.Identifier
                                  select new
                                  {
                                      ExistingRegion = existingRegion,
                                      RegionUpdateDTO = regionUpdateDTO
                                  };


            // Process updates
            foreach (var updateEntry in regionsToUpdate)
            {
                Region existingRegion = updateEntry.ExistingRegion;
                UpdateRegionDTO regionUpdateDTO = updateEntry.RegionUpdateDTO;

                if (regionUpdateDTO.Name is not null)
                {
                    existingRegion.Name = regionUpdateDTO.Name;
                }

                if (regionUpdateDTO.Value.HasValue)
                {
                    existingRegion.Value = regionUpdateDTO.Value.Value;
                }

                if (regionUpdateDTO.IsEnabled.HasValue)
                {
                    existingRegion.IsEnabled = regionUpdateDTO.IsEnabled.Value;
                }

                if (regionUpdateDTO.EncodedPolyline is not null)
                {
                    existingRegion.EncodedPolyline = regionUpdateDTO.EncodedPolyline;
                }

                if (regionUpdateDTO.StrokeColor is not null)
                {
                    existingRegion.StrokeColor = regionUpdateDTO.StrokeColor;
                }

                if (regionUpdateDTO.FillColor is not null)
                {
                    existingRegion.FillColor = regionUpdateDTO.FillColor;
                }

                updatedCount++;
            }

            if (manipulationDTO.ToDelete.Count > 0)
            {
                int count = await regions.Where(r => manipulationDTO.ToDelete.Contains(r.Identifier))
                                         .Where(r => r.DeletedAt == null)
                                         .ExecuteUpdateAsync(s => s.SetProperty(r => r.DeletedAt, DateTime.UtcNow), cancellationToken: cancellationToken);

                deletedCount = count;
            }

            await dataContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return Result<RegionManipulationResultDTO>.Success("Regiões atualizadas com sucesso", new RegionManipulationResultDTO
            {
                CreatedCount = createdCount,
                UpdatedCount = updatedCount,
                DeletedCount = deletedCount
            });
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private bool AllowedToManageRegions() => _userContext.Type is UserType.Admin or UserType.Root;
}