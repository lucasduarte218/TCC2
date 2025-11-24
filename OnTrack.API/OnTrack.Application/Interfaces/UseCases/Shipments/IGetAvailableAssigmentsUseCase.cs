using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Shipments;

namespace OnTrack.Application.Interfaces.UseCases.Shipments;

public interface IGetAvailableAssigmentsUseCase
{
    Task<Result<GetAvailableAssignmentsDTO>> ExecuteAsync(CancellationToken cancellationToken = default);
}