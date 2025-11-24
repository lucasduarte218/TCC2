using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Regions;
using OnTrack.Application.Interfaces.UseCases.Regions;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;

namespace OnTrack.Application.UseCases.Regions;

public class QueryRegionsUseCase(IDataContext dataContext) : IQueryRegionsUseCase
{
    public async Task<Result<QueryRegionsResultDTO>> ExecuteAsync(CancellationToken cancellationToken)
    {
        IDataSet<Region> regions = dataContext.Get<Region>();

        List<RegionDTO> regionResults = await regions
            .AsNoTracking()
            .Where(r => r.DeletedAt == null)
            .Select(r => new RegionDTO
            {
                Identifier = r.Identifier,
                Name = r.Name,
                Value = r.Value,
                IsEnabled = r.IsEnabled,
                EncodedPolyline = r.EncodedPolyline,
                StrokeColor = r.StrokeColor,
                FillColor = r.FillColor
            })
            .ToListAsync(cancellationToken);

        return Result<QueryRegionsResultDTO>.Success("Regiões obtidas com sucesso", new QueryRegionsResultDTO
        {
            Regions = regionResults
        });
    }
}