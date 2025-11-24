using Bogus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnTrack.API.Entities;
using OnTrack.API.Mock;
using OnTrack.Application.Entities.Orders;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Application.Interfaces.UseCases.Orders;
using OnTrack.Application.Interfaces.UseCases.Shipments;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using OnTrack.Domain.Utils;
using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Controllers.V1;

#if DEBUG
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[Authorize]
public class MockController(IDataContext dataContext,
                           ICreateOrderUseCase createOrderUseCase,
                           IGetAvailableAssigmentsUseCase getAvailableAssignmentsUseCase,
                           IAssignShipmentsUseCase assignShipmentsUseCase) : ApiControllerBase
{
    [HttpPost("orders")]
    [ProducesResponseType(typeof(ApiResponseWithResult<MockOrdersGenerationResult>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> GenerateOrders([FromBody] GenerateOrdersRequest request, CancellationToken cancellationToken)
    {
        int ordersCount = request.OrdersCount ?? 100;

        if (ordersCount > 1000)
        {
            return BadRequest("A quantidade máxima de pedidos é 1000.");
        }

        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            // Get active companies and their contracts
            var companies = await dataContext.Get<Company>()
                                             .Where(c => c.DeletedAt == null)
                                             .Select(c => new { c.CompanyId })
                                             .ToListAsync(cancellationToken);

            if (companies.Count == 0)
            {
                return BadRequest("Não existem empresas cadastradas para gerar pedidos.");
            }

            // If companyId is specified, check if it exists
            if (request.CompanyId.HasValue)
            {
                bool companyExists = companies.Any(c => c.CompanyId == request.CompanyId.Value);
                if (!companyExists)
                {
                    return BadRequest($"Empresa com ID {request.CompanyId.Value} não encontrada.");
                }
            }

            // Get existing contracts
            var contracts = await dataContext.Get<Contract>()
                                             .Where(c => c.DeletedAt == null)
                                             .Where(c => c.Status == ContractStatus.Active)
                                             .Where(c => request.CompanyId == null || c.CompanyId == request.CompanyId.Value)
                                             .Select(c => new { c.ContractId, c.CompanyId })
                                             .ToListAsync(cancellationToken);

            if (contracts.Count == 0)
            {
                return BadRequest("Não existem contratos ativos para as empresas selecionadas.");
            }

            // Get existing shipments for address samples
            var shipments = await dataContext.Get<Shipment>()
                .Where(s => s.DeletedAt == null)
                .Select(s => new
                {
                    s.Address.City,
                    s.Address.Complement,
                    s.Address.District,
                    s.Address.Number,
                    s.Address.PostalCode,
                    s.Address.Reference,
                    s.Address.State,
                    s.Address.Street,
                    s.Address.Latitude,
                    s.Address.Longitude
                })
                .ToListAsync(cancellationToken);

            if (shipments.Count == 0)
            {
                return BadRequest("Não existem endereços de entrega cadastrados para usar como amostra.");
            }

            // Create a random generator
            var random = new Random();

            // Initialize results tracking
            List<long> createdOrderIds = [];
            List<Exception> errors = [];

            for (int i = 0; i < ordersCount; i++)
            {
                try
                {
                    // Pick random contract and company
                    var randomContract = contracts[random.Next(contracts.Count)];
                    long companyId = randomContract.CompanyId;
                    long contractId = randomContract.ContractId;

                    // Pick random shipment addresses (one for pickup, one for delivery)
                    var pickupAddress = shipments[random.Next(shipments.Count)];
                    var deliveryAddress = shipments[random.Next(shipments.Count)];

                    // Create fake order with Bogus
                    var faker = new Faker("pt_BR");

                    // Determine payment method
                    var paymentMethod = faker.PickRandom<PaymentMethod>();

                    // Set installments based on payment method
                    int installments = paymentMethod == PaymentMethod.Credit
                        ? faker.Random.Int(1, 3) // For Credit, allow 1-3 installments
                        : 1;                    // For all other methods, always 1

                    var orderDto = new CreateStandardOrderDTO
                    {
                        Description = faker.Commerce.ProductName(),
                        CompanyId = companyId,
                        ContractId = contractId,
                        CustomerName = faker.Person.FullName,
                        CustomAmount = faker.Random.Bool(0.3f) ? faker.Random.Decimal(10, 100) : 0,
                        Pickup = new CreateOrderShipmentDTO
                        {
                            Address = new CreateOrderAddressDTO
                            {
                                City = pickupAddress.City ?? faker.Address.City(),
                                Complement = pickupAddress.Complement ?? faker.Address.SecondaryAddress(),
                                District = pickupAddress.District ?? faker.Address.County(),
                                Number = pickupAddress.Number ?? faker.Address.BuildingNumber(),
                                PostalCode = pickupAddress.PostalCode ?? faker.Address.ZipCode(),
                                Reference = pickupAddress.Reference ?? faker.Lorem.Sentence(3),
                                State = pickupAddress.State ?? faker.Address.StateAbbr(),
                                Street = pickupAddress.Street ?? faker.Address.StreetName(),
                                Latitude = pickupAddress.Latitude ?? (decimal)faker.Address.Latitude(),
                                Longitude = pickupAddress.Longitude ?? (decimal)faker.Address.Longitude()
                            },
                            ScheduledAt = faker.Date.FutureOffset(7),
                            Comments = faker.Random.Bool(0.3f) ? faker.Lorem.Sentence() : null
                        },
                        Delivery = new CreateOrderShipmentDTO
                        {
                            Address = new CreateOrderAddressDTO
                            {
                                City = deliveryAddress.City ?? faker.Address.City(),
                                Complement = deliveryAddress.Complement ?? faker.Address.SecondaryAddress(),
                                District = deliveryAddress.District ?? faker.Address.County(),
                                Number = deliveryAddress.Number ?? faker.Address.BuildingNumber(),
                                PostalCode = deliveryAddress.PostalCode ?? faker.Address.ZipCode(),
                                Reference = deliveryAddress.Reference ?? faker.Lorem.Sentence(3),
                                State = deliveryAddress.State ?? faker.Address.StateAbbr(),
                                Street = deliveryAddress.Street ?? faker.Address.StreetName(),
                                Latitude = deliveryAddress.Latitude ?? (decimal)faker.Address.Latitude(),
                                Longitude = deliveryAddress.Longitude ?? (decimal)faker.Address.Longitude()
                            },
                            ScheduledAt = faker.Date.FutureOffset(14),
                            Comments = faker.Random.Bool(0.3f) ? faker.Lorem.Sentence() : null
                        },
                        Payment = new CreateOrderPaymentDTO
                        {
                            Method = paymentMethod,
                            Amount = faker.Random.Decimal(50, 500),
                            Installments = installments
                        }
                    };

                    // Create order using the use case
                    var result = await createOrderUseCase.ExecuteAsync(orderDto, cancellationToken);

                    if (result.IsSuccess)
                    {
                        createdOrderIds.Add(result.Data!.OrderId);
                    }
                    else
                    {
                        errors.Add(new Exception(result.Message));
                    }
                }
                catch (Exception ex)
                {
                    errors.Add(ex);
                }
            }

            await transaction.CommitAsync(cancellationToken);

            var response = new MockOrdersGenerationResult
            {
                OrdersGenerated = createdOrderIds.Count,
                OrderIds = createdOrderIds,
                ErrorsCount = errors.Count,
                ErrorMessages = [.. errors.Select(e => e.Message)]
            };

            return Ok("Pedidos gerados com sucesso.", response);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return BadRequest($"Erro ao gerar pedidos: {ex.Message}");
        }
    }

    [HttpPost("delivery-windows")]
    [ProducesResponseType(typeof(ApiResponseWithResult<MockDeliveryWindowsGenerationResult>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized, ResponseContentType.Json)]
    public async Task<IActionResult> GenerateDeliveryWindows([FromBody] GenerateDeliveryWindowsRequest request, CancellationToken cancellationToken)
    {
        int windowsCount = request.WindowsCount ?? 5;
        int maxShipmentsPerWindow = request.MaxShipmentsPerWindow ?? 20;

        if (windowsCount <= 0)
        {
            return BadRequest("A quantidade de janelas deve ser maior que zero.");
        }

        if (maxShipmentsPerWindow <= 0 || maxShipmentsPerWindow > 20)
        {
            return BadRequest("O número máximo de entregas por janela deve estar entre 1 e 20.");
        }

        using IDataTransaction transaction = await dataContext.BeginTransactionAsync(cancellationToken);

        try
        {
            // Get available courier users
            var courierUsers = await dataContext.Get<User>()
                                               .Where(u => u.DeletedAt == null)
                                               .Where(u => u.Status == UserStatus.Active)
                                               .Where(u => u.Type == UserType.Courier)
                                               .Select(u => new { u.UserId, u.Name, u.Username })
                                               .ToListAsync(cancellationToken);

            if (courierUsers.Count == 0)
            {
                return BadRequest("Não existem entregadores cadastrados para criar janelas de entrega.");
            }

            // Create delivery windows
            var faker = new Faker("pt_BR");
            var random = new Random();

            List<DeliveryWindow> createdDeliveryWindows = [];
            List<long> createdDeliveryWindowIds = [];

            for (int i = 0; i < windowsCount; i++)
            {
                // Pick a random courier
                var randomCourier = courierUsers[random.Next(courierUsers.Count)];

                // Create the delivery window
                var deliveryWindow = new DeliveryWindow
                {
                    Description = $"Rota {DateTime.Now:yyyy-MM-dd} - {faker.Address.City()} #{i + 1}",
                    Status = DeliveryWindowStatus.Created,
                    CourierUserId = randomCourier.UserId
                };

                await dataContext.Get<DeliveryWindow>().AddAsync(deliveryWindow, cancellationToken);
                createdDeliveryWindows.Add(deliveryWindow);
            }

            await dataContext.SaveChangesAsync(cancellationToken);

            // Store delivery window IDs
            createdDeliveryWindowIds = createdDeliveryWindows.Select(dw => dw.DeliveryWindowId).ToList();

            // Get available shipments
            var availableShipmentsResult = await getAvailableAssignmentsUseCase.ExecuteAsync(cancellationToken);

            if (!availableShipmentsResult.IsSuccess || availableShipmentsResult.Data!.Shipments.Count == 0)
            {
                await transaction.CommitAsync(cancellationToken);
                return Ok("Janelas de entrega criadas, mas não há entregas disponíveis para atribuir.",
                    new MockDeliveryWindowsGenerationResult
                    {
                        DeliveryWindowsGenerated = createdDeliveryWindowIds.Count,
                        DeliveryWindowIds = createdDeliveryWindowIds,
                        ShipmentsAssigned = 0,
                        AssignmentErrors = []
                    });
            }

            // Distribute shipments across delivery windows
            var shipments = availableShipmentsResult.Data.Shipments;
            var shipmentsByOrderId = shipments.GroupBy(s => s.OrderId).ToList();

            List<AssignShipmentsDTO> assignments = [];
            List<string> assignmentErrors = [];
            int totalAssigned = 0;

            // Distribute shipments across delivery windows
            for (int i = 0; i < createdDeliveryWindowIds.Count; i++)
            {
                var deliveryWindowId = createdDeliveryWindowIds[i];
                var assignmentDTO = new AssignShipmentsDTO
                {
                    DeliveryWindowId = deliveryWindowId,
                    Shipments = []
                };

                // Calculate number of shipments for this window
                int maxPossibleShipments = Math.Min(Math.Max(1, random.Next(1, maxShipmentsPerWindow + 1)),
                                                   shipmentsByOrderId.Count - totalAssigned);

                if (maxPossibleShipments <= 0)
                    break;

                // Add shipments to this delivery window
                for (int j = 0; j < maxPossibleShipments && totalAssigned < shipmentsByOrderId.Count; j++)
                {
                    var orderShipments = shipmentsByOrderId[totalAssigned];

                    foreach (var shipment in orderShipments)
                    {
                        assignmentDTO.Shipments.Add(new AssignShipmentItemDTO
                        {
                            OrderId = shipment.OrderId,
                            Type = shipment.Type
                        });
                    }

                    totalAssigned++;
                }

                assignments.Add(assignmentDTO);
            }

            // Assign shipments to delivery windows
            if (assignments.Count > 0)
            {
                var assignmentResult = await assignShipmentsUseCase.ExecuteAsync(assignments, cancellationToken);

                if (!assignmentResult.IsSuccess)
                {
                    assignmentErrors.Add(assignmentResult.Message);
                }
            }

            await transaction.CommitAsync(cancellationToken);

            var response = new MockDeliveryWindowsGenerationResult
            {
                DeliveryWindowsGenerated = createdDeliveryWindowIds.Count,
                DeliveryWindowIds = createdDeliveryWindowIds,
                ShipmentsAssigned = totalAssigned,
                AssignmentErrors = assignmentErrors
            };

            return Ok("Janelas de entrega criadas e entregas atribuídas com sucesso.", response);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return BadRequest($"Erro ao gerar janelas de entrega: {ex.Message}");
        }
    }

    [HttpPost("delivery-windows/simulate/{deliveryWindowId:long}")]
    [ProducesResponseType(typeof(ApiResponseWithResult<SimulationResultDTO>), StatusCodes.Status200OK, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest, ResponseContentType.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound, ResponseContentType.Json)]
    public async Task<IActionResult> SimulateDeliveryWindow([FromServices] DeliveryWindowSimulator simulator,
                                                            [Required] long deliveryWindowId,
                                                            CancellationToken cancellationToken)
    {
        var result = await simulator.SimulateDeliveryWindowAsync(deliveryWindowId, cancellationToken);
        return HandleResult(result);
    }
}

public class GenerateOrdersRequest
{
    [Range(1, 1000)]
    public int? OrdersCount { get; set; }
    public long? CompanyId { get; set; }
}

public class MockOrdersGenerationResult
{
    public int OrdersGenerated { get; set; }
    public List<long> OrderIds { get; set; } = new();
    public int ErrorsCount { get; set; }
    public List<string> ErrorMessages { get; set; } = new();
}

public class GenerateDeliveryWindowsRequest
{
    [Range(1, 100)]
    public int? WindowsCount { get; set; }
    [Range(1, 20)]
    public int? MaxShipmentsPerWindow { get; set; }
}

public class MockDeliveryWindowsGenerationResult
{
    public int DeliveryWindowsGenerated { get; set; }
    public List<long> DeliveryWindowIds { get; set; } = new();
    public int ShipmentsAssigned { get; set; }
    public List<string> AssignmentErrors { get; set; } = new();
}
#endif