using Microsoft.EntityFrameworkCore;
using OnTrack.Application.Entities;
using OnTrack.Application.Entities.Orders;
using OnTrack.Application.Entities.RouteCalculation;
using OnTrack.Application.Extensions;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Financial;
using OnTrack.Application.Interfaces.Mapping;
using OnTrack.Application.Interfaces.UseCases.Orders;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Application.UseCases.Orders;

public class CreateOrderUseCase(IDataContext dataContext,
                               IUserContextService userContextService,
                               IMapService routeCalculationService,
                               IContractBillingService contractBillingService) : ICreateOrderUseCase
{
    public async Task<Result<CreateStandardOrderResultDTO>> ExecuteAsync(CreateStandardOrderDTO createOrderDTO, CancellationToken cancellationToken)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(createOrderDTO);

            IDataSet<Order> orderRepository = dataContext.Get<Order>();
            IDataSet<Contract> contractRepository = dataContext.Get<Contract>();
            IDataSet<Shipment> shipmentRepository = dataContext.Get<Shipment>();
            IDataSet<OrderStatusHistory> orderStatusHistoryRepository = dataContext.Get<OrderStatusHistory>();
            IDataSet<Payment> paymentRepository = dataContext.Get<Payment>();

            Contract? contract = await contractRepository.Where(c => c.DeletedAt == null)
                                                         .Where(c => c.ContractId == createOrderDTO.ContractId)
                                                         .Where(c => c.CompanyId == createOrderDTO.CompanyId)
                                                         .Where(c => c.Status == ContractStatus.Active)
                                                         .OrderBy(c => c.ContractId)
                                                         .AsNoTracking()
                                                         .FirstOrDefaultAsync(cancellationToken: cancellationToken);

            if (contract is null)
            {
                return Result<CreateStandardOrderResultDTO>.Failure("Contrato não encontrado", ResultErrorType.NotFound);
            }

            Coordinate origin = new()
            {
                Latitude = createOrderDTO.Pickup.Address.Latitude,
                Longitude = createOrderDTO.Pickup.Address.Longitude,
            };
            Coordinate destination = new()
            {
                Latitude = createOrderDTO.Delivery.Address.Latitude,
                Longitude = createOrderDTO.Delivery.Address.Longitude
            };

            RouteCalculationParameters parameters = new()
            {
                Origin = origin,
                Destination = destination
            };

            RouteCalculationResult routeCalculationResult = await routeCalculationService.CalculateRouteAsync(parameters, cancellationToken);

            if (!routeCalculationResult.IsSuccess)
            {
                return Result<CreateStandardOrderResultDTO>.Failure("Erro ao calcular a rota", ResultErrorType.BusinessError);
            }

            // Criar order        
            Order order = new()
            {
                Description = createOrderDTO.Description.SafeTrimAndTruncateOrEmpty(200),
                CompanyId = createOrderDTO.CompanyId,
                Type = OrderType.Standard,
                CustomerName = createOrderDTO.CustomerName.SafeTrimAndTruncateOrEmpty(200),
                RouteInfo = new RouteInfoDetails
                {
                    CalculatedAt = DateTime.UtcNow,
                    EncodedPolyline = routeCalculationResult.EncodedPolyline!,
                    DistanceInMeters = routeCalculationResult.DistanceInMeters!.Value,
                    DurationInSeconds = (int)Math.Round(routeCalculationResult.Duration!.Value.TotalSeconds),
                },
            };

            Payment payment = new()
            {
                Order = order,
                Amount = createOrderDTO.Payment.Amount,
                Method = createOrderDTO.Payment.Method,
                Installments = createOrderDTO.Payment.Installments,
                Status = PaymentStatus.Pending,
                CollectedAt = null,
                CollectedBy = null,
            };

            // Criar transação
            using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

            try
            {
                UserContext userContext = userContextService.GetUserContext();

                order.Status = userContext.Type switch
                {
                    UserType.Root or UserType.Admin or UserType.Operator => OrderStatus.Confirmed,
                    UserType.Merchant => OrderStatus.Created,
                    _ => throw new NotImplementedException(),
                };

                order.Type = OrderType.Standard;

                await orderRepository.AddAsync(order, cancellationToken);

                await paymentRepository.AddAsync(payment, cancellationToken);

                await dataContext.SaveChangesAsync(cancellationToken);

                // Criar shipment pickup
                CreateOrderShipmentDTO pickupDTO = createOrderDTO.Pickup;
                Shipment pickup = new()
                {
                    OrderId = order.OrderId,
                    Address = new Address
                    {
                        City = pickupDTO.Address.City.SafeTrimAndTruncateOrEmpty(100),
                        Complement = pickupDTO.Address.Complement.SafeTrimAndTruncateOrEmpty(100),
                        District = pickupDTO.Address.District.SafeTrimAndTruncateOrEmpty(100),
                        Number = pickupDTO.Address.Number.SafeTrimAndTruncateOrEmpty(20),
                        PostalCode = pickupDTO.Address.PostalCode.SafeTrimAndTruncateOrEmpty(20),
                        Reference = pickupDTO.Address.Reference.SafeTrimAndTruncateOrEmpty(200),
                        State = pickupDTO.Address.State.SafeTrimAndTruncateOrEmpty(100),
                        Street = pickupDTO.Address.Street.SafeTrimAndTruncateOrEmpty(100),
                        Latitude = pickupDTO.Address.Latitude,
                        Longitude = pickupDTO.Address.Longitude,
                    },
                    Status = ShipmentStatus.Awaiting,
                    Type = ShipmentType.Pickup,
                    ScheduledAt = pickupDTO.ScheduledAt,
                };

                // Criar shipment delivery
                CreateOrderShipmentDTO deliveryDTO = createOrderDTO.Delivery;
                Shipment delivery = new()
                {
                    OrderId = order.OrderId,
                    Address = new Address
                    {
                        City = deliveryDTO.Address.City.SafeTrimAndTruncateOrEmpty(100),
                        Complement = deliveryDTO.Address.Complement.SafeTrimAndTruncateOrEmpty(100),
                        District = deliveryDTO.Address.District.SafeTrimAndTruncateOrEmpty(100),
                        Number = deliveryDTO.Address.Number.SafeTrimAndTruncateOrEmpty(20),
                        PostalCode = deliveryDTO.Address.PostalCode.SafeTrimAndTruncateOrEmpty(20),
                        Reference = deliveryDTO.Address.Reference.SafeTrimAndTruncateOrEmpty(200),
                        State = deliveryDTO.Address.State.SafeTrimAndTruncateOrEmpty(100),
                        Street = deliveryDTO.Address.Street.SafeTrimAndTruncateOrEmpty(100),
                        Latitude = deliveryDTO.Address.Latitude,
                        Longitude = deliveryDTO.Address.Longitude,
                    },
                    Status = ShipmentStatus.Awaiting,
                    Type = ShipmentType.Delivery,
                    ScheduledAt = deliveryDTO.ScheduledAt,
                };

                await shipmentRepository.AddAsync(pickup, cancellationToken);
                await shipmentRepository.AddAsync(delivery, cancellationToken);

                OrderStatusHistory history = new()
                {
                    Status = order.Status,
                    Order = order
                };
                await orderStatusHistoryRepository.AddAsync(history, cancellationToken);

                await dataContext.SaveChangesAsync(cancellationToken);

                if (createOrderDTO.CustomAmount > 0)
                {
                    await contractBillingService.HandleOrderCreatedAsync(order, contract, createOrderDTO.CustomAmount, cancellationToken);
                }
                else
                {
                    await contractBillingService.HandleOrderCreatedAsync(order, contract, cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);

                CreateStandardOrderResultDTO result = new()
                {
                    Description = order.Description,
                    OrderId = order.OrderId,
                    Status = order.Status,
                    Type = order.Type,
                };

                return Result<CreateStandardOrderResultDTO>.Success("Pedido criado com sucesso.", result);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result<CreateStandardOrderResultDTO>.Failure($"Erro interno ao criar o pedido: {ex.Message}", ResultErrorType.BusinessError);
            }
        }
        catch (Exception ex)
        {
            return Result<CreateStandardOrderResultDTO>.Failure($"Erro ao processar a requisição: {ex.Message}", ResultErrorType.BusinessError);
        }
    }
}