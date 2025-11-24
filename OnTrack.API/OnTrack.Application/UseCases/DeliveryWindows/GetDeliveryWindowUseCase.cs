using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Address;
using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.DeliveryWindows;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.DeliveryWindows;

public class GetDeliveryWindowUseCase(IDataContext dataContext, IUserContextService userContextService) : IGetDeliveryWindowUseCase
{
    public async Task<Result<GetDeliveryWindowResultDTO>> ExecuteAsync(long deliveryWindowId, CancellationToken cancellationToken)
    {
        IQueryable<DeliveryWindow> query = dataContext.Get<DeliveryWindow>()
                                                      .Where(dw => dw.DeliveryWindowId == deliveryWindowId)
                                                      .Where(dw => dw.DeletedAt == null)
                                                      .AsNoTracking();

        UserContext userContext = userContextService.GetUserContext();

        switch (userContext.Type)
        {
            case UserType.Courier:
                query = query.Where(x => x.CourierUserId == userContext.UserId);
                break;
            case UserType.Merchant:
                return Result<GetDeliveryWindowResultDTO>.Failure(
                    "Usuário não autorizado a consultar janelas de entrega",
                    ResultErrorType.Unauthorized);
        }


        GetDeliveryWindowResultDTO? result = await query.Select(dw => new GetDeliveryWindowResultDTO()
        {
            DeliveryWindowId = dw.DeliveryWindowId,
            Description = dw.Description,
            Status = dw.Status,
            Shipments = dw.Shipments.Select(s => new GetDetailedShipmentResultDTO
            {
                OrderId = s.OrderId,
                OrderDescription = s.Order!.Description,
                ShipmentId = s.ShipmentId,
                Status = s.Status,
                Type = s.Type,
                Comments = s.Comments,
                Address = MapAddress(s.Address!),
                ScheduledAt = s.ScheduledAt,
            }).ToList(),
            Courier = dw.Courier != null ? new Entities.Users.GetUserResultDTO
            {
                Name = dw.Courier.Name,
                Username = dw.Courier.Username
            } : null,
        }).FirstOrDefaultAsync(cancellationToken);

        return result is null
            ? Result<GetDeliveryWindowResultDTO>.Failure("Rota não encontrada", ResultErrorType.NotFound)
            : Result<GetDeliveryWindowResultDTO>.Success(
            "Consulta de janela de entrega realizada com sucesso",
            result);
    }

    private static AddressDTO MapAddress(Address address)
    {
        return new AddressDTO
        {
            Street = address.Street,
            Number = address.Number,
            Complement = address.Complement,
            District = address.District,
            PostalCode = address.PostalCode,
            Reference = address.Reference,
            City = address.City,
            State = address.State,
            Latitude = address.Latitude,
            Longitude = address.Longitude
        };
    }
}