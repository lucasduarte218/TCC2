using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Interfaces.UseCases.Shipments;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;

namespace OnTrack.Application.UseCases.Shipments;

public class GetAvailableAssignmentsUseCase(IDataContext dataContext) : IGetAvailableAssigmentsUseCase
{
    public async Task<Result<GetAvailableAssignmentsDTO>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        IDataSet<DeliveryWindow> deliveryWindows = dataContext.Get<DeliveryWindow>();
        IDataSet<Shipment> shipments = dataContext.Get<Shipment>();
        IDataSet<Order> orders = dataContext.Get<Order>();

        List<AvailableDeliveryWindowDTO> deliveryWindowsResult = await deliveryWindows.AsNoTracking()
                                                                                        .Where(dw => dw.DeletedAt == null)
                                                                                        .Where(dw => dw.Status == Domain.Enums.DeliveryWindowStatus.Created)
                                                                                        .Select(dw => new AvailableDeliveryWindowDTO
                                                                                        {
                                                                                            DeliveryWindowId = dw.DeliveryWindowId,
                                                                                            Description = dw.Description,
                                                                                            Status = Domain.Enums.DeliveryWindowStatus.Created,
                                                                                            Courier = dw.Courier != null ? new GetUserResultDTO
                                                                                            {
                                                                                                Name = dw.Courier.Name,
                                                                                                Username = dw.Courier.Username
                                                                                            } : null
                                                                                        })
                                                                                        .ToListAsync(cancellationToken);
        List<AvailableShipmentAssignmentsDTO> shipmentsResult = await (from s in shipments
                                                             join o in orders on new { s.OrderId, DeletedAt = null as DateTimeOffset? } equals new { o.OrderId, o.DeletedAt }
                                                             where s.DeletedAt == null && s.Status == Domain.Enums.ShipmentStatus.Awaiting
                                                             select new AvailableShipmentAssignmentsDTO
                                                             {
                                                                 OrderId = s.OrderId,
                                                                 DeliveryWindowId = s.DeliveryWindowId,
                                                                 Status = Domain.Enums.ShipmentStatus.Awaiting,
                                                                 Type = s.Type,
                                                                 OrderDescription = o.Description,
                                                                 Address = new Entities.Address.AddressDTO
                                                                 {
                                                                     City = s.Address.City,
                                                                     Complement = s.Address.Complement,
                                                                     District = s.Address.District,
                                                                     Latitude = s.Address.Latitude,
                                                                     Longitude = s.Address.Longitude,
                                                                     Number = s.Address.Number,
                                                                     PostalCode = s.Address.PostalCode,
                                                                     Reference = s.Address.Reference,
                                                                     State = s.Address.State,
                                                                     Street = s.Address.Street,
                                                                 }
                                                             })
                                                            .AsNoTracking()
                                                            .ToListAsync(cancellationToken: cancellationToken);

        var result = Result<GetAvailableAssignmentsDTO>.Success("Sucesso", new GetAvailableAssignmentsDTO
        {
            DeliveryWindows = deliveryWindowsResult,
            Shipments = shipmentsResult,
        });

        return result;
    }
}