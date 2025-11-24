using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Orders;
using OnTrack.Application.Entities.RouteCalculation;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Application.Entities.Users;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.UseCases.Orders;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Orders;

public class GetOrderUseCase(IDataContext dataContext, IUserContextService userContextService) : IGetOrderUseCase
{
    public async Task<Result<GetOrderResultDTO>> ExecuteAsync(long orderId, CancellationToken cancellationToken)
    {
        try
        {
            IQueryable<Order> query = dataContext.Get<Order>().Where(o => o.DeletedAt == null);

            UserContext userContext = userContextService.GetUserContext();

            if (userContext.CompanyId is not null)
            {
                query = query.Where(o => o.CompanyId == userContext.CompanyId);
            }

            IQueryable<GetOrderHistoryResultDTO> historyQuery = from history in dataContext.Get<OrderStatusHistory>()
                                                                join user in dataContext.Get<User>() on history.CreatedByUserId equals user.UserId
                                                                where history.OrderId == orderId && history.DeletedAt == null
                                                                orderby history.CreatedAt descending, history.OrderStatusHistoryId descending
                                                                select
                                                                new GetOrderHistoryResultDTO
                                                                {
                                                                    Status = history.Status,
                                                                    Date = history.CreatedAt,
                                                                    User = new GetUserResultDTO
                                                                    {
                                                                        Username = user.DeletedAt == null ? user.Username : "[DELETADO]",
                                                                        Name = user.Name,
                                                                        Type = user.Type,
                                                                    }
                                                                };

            IQueryable<GetOrderShipmentDTO> shipmentQuery = from s in dataContext.Get<Shipment>()
                                                            join o in query on new { s.OrderId, DeletedAt = null as DateTimeOffset? } equals new { o.OrderId, o.DeletedAt }
                                                            where s.OrderId == orderId
                                                            select new GetOrderShipmentDTO
                                                            {
                                                                Status = s.Status,
                                                                Type = s.Type,
                                                                Address = s.Address == null ? null : new Application.Entities.Address.AddressDTO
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
                                                                },
                                                                DeliveryWindowId = s.DeliveryWindowId,
                                                                Comments = s.Comments,
                                                                ScheduledAt = s.ScheduledAt
                                                            };

            List<GetOrderShipmentDTO> shipments = await shipmentQuery.AsNoTracking()
                                                                     .ToListAsync(cancellationToken);

            GetOrderResultDTO? order = await query.Select(o => new GetOrderResultDTO
            {
                OrderId = o.OrderId,
                Description = o.Description,
                Status = o.Status,
                Type = o.Type,
                CustomerName = o.CustomerName,
                Company = o.Company == null ? null : new GetCompanyResultDTO()
                {
                    CompanyId = o.Company.CompanyId,
                    Name = o.Company.Name,
                },
                CreatedAt = o.CreatedAt,
                RouteInfoDetails = o.RouteInfo == null ? null : new RouteInfoDetailsDTO
                {
                    CalculatedAt = o.RouteInfo.CalculatedAt,
                    DistanceInMeters = o.RouteInfo.DistanceInMeters,
                    Duration = TimeSpan.FromSeconds(o.RouteInfo.DurationInSeconds),
                    EncodedPolyline = o.RouteInfo.EncodedPolyline,
                    Price = o.RouteInfo.Price,
                },
                Payment = new GetOrderPaymentResultDTO
                {
                    Amount = o.Payment.Amount,
                    Installments = o.Payment.Installments,
                    Method = o.Payment.Method,
                    CollectedAt = o.Payment.CollectedAt,
                    CollectedBy = o.Payment.CollectedBy != null ? new GetUserResultDTO
                    {
                        Username = o.Payment.CollectedBy.Username,
                        Name = o.Payment.CollectedBy.Name,
                        Type = o.Payment.CollectedBy.Type,
                    } : null,
                    Comments = o.Payment.Comments,
                    Status = o.Payment.Status,
                },
                Comments = o.Comments,
            }).FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);

            if (order is null)
                return Result<GetOrderResultDTO>.Failure("Pedido não encontrado", ResultErrorType.NotFound);

            order.StatusHistory = await historyQuery.AsNoTracking().ToListAsync(cancellationToken);
            order.Pickup = shipments.FirstOrDefault(s => s.Type == ShipmentType.Pickup);
            order.Delivery = shipments.FirstOrDefault(s => s.Type == ShipmentType.Delivery);

            return Result<GetOrderResultDTO>.Success("Pedido encontrado com sucesso", order);
        }
        catch (Exception ex)
        {
            return Result<GetOrderResultDTO>.Failure($"Erro interno ao buscar pedido: {ex.Message}", ResultErrorType.BusinessError);
        }
    }
}