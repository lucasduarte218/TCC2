using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Shipments;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Shipments;

public class AssignShipmentsUseCase(IDataContext dataContext, IUserContextService userContextService) : IAssignShipmentsUseCase
{
    private readonly UserContext _userContext = userContextService.GetUserContext();

    public async Task<Result<AssignShipmentsResultDTO>> ExecuteAsync(List<AssignShipmentsDTO> assignShipmentsDTOs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(assignShipmentsDTOs);

        if (assignShipmentsDTOs.Count == 0)
        {
            return Result<AssignShipmentsResultDTO>.Failure("Nenhuma rota informada", ResultErrorType.BusinessError);
        }

        if (!AllowedToAssignOrders())
        {
            return Result<AssignShipmentsResultDTO>.Failure("Você não tem permissão para executar essa ação", ResultErrorType.Unauthorized);
        }

        assignShipmentsDTOs = [.. assignShipmentsDTOs.GroupBy(dto => dto.DeliveryWindowId)
                                                     .Select(g => new AssignShipmentsDTO
                                                     {
                                                         DeliveryWindowId = g.Key,
                                                         Shipments = [.. g.SelectMany(dto => dto.Shipments)
                                                                          .DistinctBy(dto => (dto.OrderId, dto.Type))]
                                                     })];

        List<long> assignShpmentsDeliveryWindowIds = [.. assignShipmentsDTOs.Where(x => x.DeliveryWindowId is not null)
                                                                             .Select(dto => dto.DeliveryWindowId!.Value)];

        IDataSet<DeliveryWindow> deliveryWindows = dataContext.Get<DeliveryWindow>();
        IDataSet<Shipment> shipments = dataContext.Get<Shipment>();

        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {

            HashSet<long> deliveryWindowIds = [.. await deliveryWindows.AsNoTracking()
                                                                       .Where(dw => dw.DeletedAt == null)
                                                                       .Where(dw => dw.Status == DeliveryWindowStatus.Created)
                                                                       .Where(dw => assignShpmentsDeliveryWindowIds.Contains(dw.DeliveryWindowId))
                                                                       .Select(dw => dw.DeliveryWindowId)
                                                                       .ToListAsync(cancellationToken)];

            int successCount = 0;
            int failCount = 0;

            foreach (AssignShipmentsDTO assignmentDTO in assignShipmentsDTOs)
            {
                if (assignmentDTO.DeliveryWindowId is not null && !deliveryWindowIds.Contains(assignmentDTO.DeliveryWindowId.Value))
                {
                    failCount += assignmentDTO.Shipments.Count;
                    continue;
                }

                foreach (IGrouping<ShipmentType, AssignShipmentItemDTO> shipmentsByType in assignmentDTO.Shipments.GroupBy(x => x.Type))
                {
                    List<AssignShipmentItemDTO> assigns = [.. shipmentsByType];

                    int count = await shipments.Where(s => assigns.Select(x => x.OrderId).Contains(s.OrderId))
                                               .Where(s => s.Type == shipmentsByType.Key)
                                               .Where(s => s.Status == ShipmentStatus.Awaiting)
                                               .Where(s => s.DeletedAt == null)
                                               .ExecuteUpdateAsync(setter => setter.SetProperty(s => s.DeliveryWindowId, assignmentDTO.DeliveryWindowId)
                                                                                   .SetProperty(s => s.UpdatedAt, DateTime.UtcNow)
                                                                                   .SetProperty(s => s.UpdatedByUserId, _userContext.UserId),
                                               cancellationToken);

                    successCount += count;
                    failCount += assigns.Count - count;
                }
            }

            await transaction.CommitAsync(cancellationToken);

            return Result<AssignShipmentsResultDTO>.Success("Atribuição concluída", new AssignShipmentsResultDTO
            {
                AssignedSuccessCount = successCount,
                AssignedFailureCount = failCount,
            });
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<AssignShipmentsResultDTO>.Failure("Erro ao atribuir movimentações", ResultErrorType.BusinessError);
        }
    }

    private bool AllowedToAssignOrders() => _userContext.Type is UserType.Admin or UserType.Root;
}