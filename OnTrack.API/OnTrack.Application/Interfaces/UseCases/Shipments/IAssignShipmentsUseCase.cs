using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Shipments;

namespace OnTrack.Application.Interfaces.UseCases.Shipments;

public interface IAssignShipmentsUseCase
{
    Task<Result<AssignShipmentsResultDTO>> ExecuteAsync(List<AssignShipmentsDTO> assignShipmentsDTOs, CancellationToken cancellationToken);
}