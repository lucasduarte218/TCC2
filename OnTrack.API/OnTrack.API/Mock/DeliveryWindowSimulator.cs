using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnTrack.Application.Entities;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Domain.Enums;
using System.Text;

namespace OnTrack.API.Mock;

#if DEBUG
public class DeliveryWindowSimulator
{
    private readonly IDataContext _dataContext;
    private readonly ILogger<DeliveryWindowSimulator> _logger;

    public DeliveryWindowSimulator(IDataContext dataContext, ILogger<DeliveryWindowSimulator> logger)
    {
        _dataContext = dataContext;
        _logger = logger;
    }

    /// <summary>
    /// Simulates the entire delivery window flow from start to completion with realistic timing
    /// </summary>
    public async Task<Result<SimulationResultDTO>> SimulateDeliveryWindowAsync(
        long deliveryWindowId, 
        CancellationToken cancellationToken)
    {
        var simulationLog = new StringBuilder();
        simulationLog.AppendLine($"Started simulation for delivery window {deliveryWindowId} at {DateTime.Now}");

        try
        {
            using var transaction = await _dataContext.BeginTransactionAsync(cancellationToken);

            // Verify the delivery window exists and is in Created status
            var deliveryWindow = await _dataContext.Get<DeliveryWindow>()
                .Where(dw => dw.DeliveryWindowId == deliveryWindowId)
                .Where(dw => dw.DeletedAt == null)
                .Select(dw => new 
                {
                    dw.DeliveryWindowId,
                    dw.Status,
                    dw.CourierUserId,
                    ShipmentsCount = dw.Shipments.Count(s => s.DeletedAt == null)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (deliveryWindow == null)
            {
                return Result<SimulationResultDTO>.Failure(
                    $"DeliveryWindow {deliveryWindowId} not found", 
                    ResultErrorType.NotFound);
            }

            if (deliveryWindow.Status != DeliveryWindowStatus.Created)
            {
                return Result<SimulationResultDTO>.Failure(
                    $"DeliveryWindow {deliveryWindowId} is not in Created status. Current status: {deliveryWindow.Status}", 
                    ResultErrorType.BusinessError);
            }

            if (deliveryWindow.ShipmentsCount == 0)
            {
                return Result<SimulationResultDTO>.Failure(
                    $"DeliveryWindow {deliveryWindowId} has no shipments assigned", 
                    ResultErrorType.BusinessError);
            }

            // Get the courier user ID for this delivery window (needed for audit fields)
            long? courierUserId = deliveryWindow.CourierUserId;
            if (courierUserId == null)
            {
                return Result<SimulationResultDTO>.Failure(
                    $"DeliveryWindow {deliveryWindowId} has no courier assigned", 
                    ResultErrorType.BusinessError);
            }

            // 1. Start the delivery window
            DateTimeOffset startTime = DateTimeOffset.UtcNow;
            await StartDeliveryWindowAsync(deliveryWindowId, courierUserId.Value, startTime, simulationLog);

            // 2. Get all shipments for this delivery window
            var shipments = await _dataContext.Get<Shipment>()
                .Where(s => s.DeletedAt == null)
                .Where(s => s.DeliveryWindowId == deliveryWindowId)
                .Select(s => new 
                {
                    s.ShipmentId,
                    s.OrderId,
                    s.Type,
                    s.Status,
                    HasOrder = s.Order != null && s.Order.DeletedAt == null,
                    s.Order.CustomerName,
                    OrderStatus = s.Order.Status
                })
                .OrderBy(s => s.OrderId)
                .ThenBy(s => s.Type)
                .ToListAsync(cancellationToken);

            simulationLog.AppendLine($"Found {shipments.Count} shipments to process");

            // Group shipments by order ID for more realistic processing
            var shipmentsByOrderId = shipments.GroupBy(s => s.OrderId).ToList();

            // Tracking for simulation
            int completedShipments = 0;
            int totalShipments = shipments.Count;
            DateTimeOffset currentSimulationTime = startTime;

            // 3. Process each order's shipments
            // Important: We need to follow the correct business process for each shipment type
            foreach (var orderShipments in shipmentsByOrderId)
            {
                long orderId = orderShipments.Key;
                simulationLog.AppendLine($"Processing order {orderId}");
                
                // Get shipments by type
                var pickups = orderShipments.Where(s => s.Type == ShipmentType.Pickup).ToList();
                var deliveries = orderShipments.Where(s => s.Type == ShipmentType.Delivery).ToList();

                // First process all pickups (pickups must be completed before deliveries)
                foreach (var pickup in pickups)
                {
                    // Add realistic time for driving to pickup location
                    currentSimulationTime = currentSimulationTime.AddMinutes(GetRandomTravelTime());
                    
                    // Start the pickup
                    await StartShipmentAsync(
                        pickup.OrderId, 
                        ShipmentType.Pickup, 
                        courierUserId.Value, 
                        currentSimulationTime, 
                        simulationLog);
                    
                    // Add time for the pickup process
                    currentSimulationTime = currentSimulationTime.AddMinutes(GetRandomPickupTime());
                    
                    // Complete the pickup - this will set the order status to AtWarehouse
                    await CompleteShipmentAsync(
                        pickup.OrderId, 
                        ShipmentType.Pickup, 
                        courierUserId.Value, 
                        currentSimulationTime, 
                        $"Coleta realizada às {currentSimulationTime.ToLocalTime():HH:mm}", 
                        simulationLog);
                    
                    completedShipments++;
                }
                
                // Then process all deliveries, but only if the order is at warehouse status
                // (meaning all pickups have been completed)
                foreach (var delivery in deliveries)
                {
                    // Check if the order is in the right state for delivery
                    // We need to refresh the order status since it might have changed during pickup
                    var orderStatus = await _dataContext.Get<Order>()
                        .Where(o => o.OrderId == delivery.OrderId)
                        .Where(o => o.DeletedAt == null)
                        .Select(o => o.Status)
                        .FirstOrDefaultAsync(cancellationToken);

                    // We can only deliver if the order is in AtWarehouse status
                    if (orderStatus != OrderStatus.AtWarehouse)
                    {
                        simulationLog.AppendLine($"Skipping delivery for order {delivery.OrderId} - Order is not in AtWarehouse status (current: {orderStatus})");
                        continue;
                    }
                    
                    // Add realistic time for driving from warehouse to delivery location
                    currentSimulationTime = currentSimulationTime.AddMinutes(GetRandomTravelTime());
                    
                    // Start the delivery
                    await StartShipmentAsync(
                        delivery.OrderId, 
                        ShipmentType.Delivery, 
                        courierUserId.Value, 
                        currentSimulationTime, 
                        simulationLog);
                    
                    // Add time for the delivery process
                    currentSimulationTime = currentSimulationTime.AddMinutes(GetRandomDeliveryTime());
                    
                    // Complete the delivery - this will set the order status to Delivered
                    await CompleteShipmentAsync(
                        delivery.OrderId, 
                        ShipmentType.Delivery, 
                        courierUserId.Value, 
                        currentSimulationTime, 
                        $"Entrega realizada às {currentSimulationTime.ToLocalTime():HH:mm} para {delivery.CustomerName}", 
                        simulationLog);
                    
                    completedShipments++;
                }
                
                simulationLog.AppendLine($"Completed processing for order {orderId}");
            }

            // Check if all shipments are completed now
            bool allShipmentsCompleted = await _dataContext.Get<Shipment>()
                .Where(s => s.DeliveryWindowId == deliveryWindowId)
                .Where(s => s.DeletedAt == null)
                .AllAsync(s => s.Status == ShipmentStatus.Completed, cancellationToken);

            if (!allShipmentsCompleted)
            {
                // There might be shipments that couldn't be completed due to business rules
                simulationLog.AppendLine("Not all shipments could be completed due to business process constraints.");
                simulationLog.AppendLine("This is normal if some orders have pickups but no deliveries, or vice versa.");
                
                // Count how many are still pending
                int pendingShipments = await _dataContext.Get<Shipment>()
                    .Where(s => s.DeliveryWindowId == deliveryWindowId)
                    .Where(s => s.DeletedAt == null)
                    .Where(s => s.Status != ShipmentStatus.Completed)
                    .CountAsync(cancellationToken);
                
                simulationLog.AppendLine($"Remaining pending shipments: {pendingShipments}");
                
                // Complete the remaining shipments to finish the simulation
                // In a real scenario, these would be handled by different delivery windows
                simulationLog.AppendLine("Forcing completion of remaining shipments to finish simulation...");
                
                await _dataContext.Get<Shipment>()
                    .Where(s => s.DeliveryWindowId == deliveryWindowId)
                    .Where(s => s.DeletedAt == null)
                    .Where(s => s.Status != ShipmentStatus.Completed)
                    .ExecuteUpdateAsync(
                        setter => setter
                            .SetProperty(s => s.Status, ShipmentStatus.Completed)
                            .SetProperty(s => s.Comments, "Completed administratively to finish simulation")
                            .SetProperty(s => s.UpdatedAt, currentSimulationTime)
                            .SetProperty(s => s.UpdatedByUserId, courierUserId.Value),
                        cancellationToken);
            }

            // 4. Complete the delivery window after all shipments are processed
            await CompleteDeliveryWindowAsync(
                deliveryWindowId, 
                courierUserId.Value, 
                currentSimulationTime, 
                simulationLog);

            await transaction.CommitAsync(cancellationToken);

            TimeSpan totalDuration = currentSimulationTime - startTime;
            
            simulationLog.AppendLine($"Simulation completed. Total duration: {totalDuration.TotalHours:F1} hours");
            simulationLog.AppendLine($"Delivery window {deliveryWindowId} successfully completed with {completedShipments} shipments");

            return Result<SimulationResultDTO>.Success(
                "Simulation completed successfully", 
                new SimulationResultDTO
                {
                    DeliveryWindowId = deliveryWindowId,
                    StartTime = startTime.DateTime.ToLocalTime(),
                    EndTime = currentSimulationTime.DateTime.ToLocalTime(),
                    TotalDurationHours = totalDuration.TotalHours,
                    ProcessedShipments = completedShipments,
                    SimulationLog = simulationLog.ToString()
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during delivery window simulation");
            simulationLog.AppendLine($"ERROR: {ex.Message}");
            return Result<SimulationResultDTO>.Failure(
                $"Error during simulation: {ex.Message}", 
                ResultErrorType.BusinessError);
        }
    }

    private async Task StartDeliveryWindowAsync(
        long deliveryWindowId, 
        long courierUserId, 
        DateTimeOffset startTime,
        StringBuilder log)
    {
        log.AppendLine($"Starting delivery window {deliveryWindowId} at {startTime.ToLocalTime():yyyy-MM-dd HH:mm:ss}");

        int rowsAffected = await _dataContext.Get<DeliveryWindow>()
            .Where(dw => dw.DeliveryWindowId == deliveryWindowId)
            .Where(dw => dw.Status == DeliveryWindowStatus.Created)
            .Where(dw => dw.DeletedAt == null)
            .ExecuteUpdateAsync(
                setter => setter
                    .SetProperty(dw => dw.Status, DeliveryWindowStatus.InProgress)
                    .SetProperty(dw => dw.UpdatedAt, startTime)
                    .SetProperty(dw => dw.UpdatedByUserId, courierUserId));

        if (rowsAffected == 0)
        {
            throw new InvalidOperationException($"Failed to start delivery window {deliveryWindowId}");
        }

        log.AppendLine($"Delivery window {deliveryWindowId} started successfully");
    }

    private async Task StartShipmentAsync(
        long orderId, 
        ShipmentType shipmentType, 
        long courierUserId, 
        DateTimeOffset startTime,
        StringBuilder log)
    {
        string shipmentTypeStr = shipmentType == ShipmentType.Pickup ? "coleta" : "entrega";
        log.AppendLine($"Starting {shipmentTypeStr} for order {orderId} at {startTime.ToLocalTime():HH:mm:ss}");

        int rowsAffected = await _dataContext.Get<Shipment>()
            .Where(s => s.OrderId == orderId)
            .Where(s => s.Type == shipmentType)
            .Where(s => s.Status == ShipmentStatus.Awaiting)
            .Where(s => s.DeletedAt == null)
            .ExecuteUpdateAsync(
                setter => setter
                    .SetProperty(s => s.Status, ShipmentStatus.InProgress)
                    .SetProperty(s => s.UpdatedAt, startTime)
                    .SetProperty(s => s.UpdatedByUserId, courierUserId));

        if (rowsAffected == 0)
        {
            throw new InvalidOperationException($"Failed to start {shipmentTypeStr} for order {orderId}");
        }

        log.AppendLine($"{shipmentTypeStr} for order {orderId} started successfully");
    }

    private async Task CompleteShipmentAsync(
        long orderId, 
        ShipmentType shipmentType, 
        long courierUserId, 
        DateTimeOffset completionTime,
        string comments,
        StringBuilder log)
    {
        string shipmentTypeStr = shipmentType == ShipmentType.Pickup ? "coleta" : "entrega";
        log.AppendLine($"Completing {shipmentTypeStr} for order {orderId} at {completionTime.ToLocalTime():HH:mm:ss}");

        // Get the shipment ID for creating order status history
        var shipment = await _dataContext.Get<Shipment>()
            .Where(s => s.OrderId == orderId)
            .Where(s => s.Type == shipmentType)
            .Where(s => s.Status == ShipmentStatus.InProgress)
            .Where(s => s.DeletedAt == null)
            .Select(s => new { s.ShipmentId, s.OrderId })
            .FirstOrDefaultAsync();

        if (shipment == null)
        {
            throw new InvalidOperationException($"Shipment for order {orderId} and type {shipmentType} not found or not in progress");
        }

        // 1. Update the shipment status
        int rowsAffected = await _dataContext.Get<Shipment>()
            .Where(s => s.OrderId == orderId)
            .Where(s => s.Type == shipmentType)
            .Where(s => s.Status == ShipmentStatus.InProgress)
            .Where(s => s.DeletedAt == null)
            .ExecuteUpdateAsync(
                setter => setter
                    .SetProperty(s => s.Status, ShipmentStatus.Completed)
                    .SetProperty(s => s.Comments, comments)
                    .SetProperty(s => s.UpdatedAt, completionTime)
                    .SetProperty(s => s.UpdatedByUserId, courierUserId));

        if (rowsAffected == 0)
        {
            throw new InvalidOperationException($"Failed to complete {shipmentTypeStr} for order {orderId}");
        }

        // 2. Update order status based on shipment type
        OrderStatus newOrderStatus = shipmentType == ShipmentType.Pickup 
            ? OrderStatus.AtWarehouse 
            : OrderStatus.Delivered;

        rowsAffected = await _dataContext.Get<Order>()
            .Where(o => o.OrderId == orderId)
            .Where(o => o.DeletedAt == null)
            .ExecuteUpdateAsync(
                setter => setter
                    .SetProperty(o => o.Status, newOrderStatus)
                    .SetProperty(o => o.UpdatedAt, completionTime)
                    .SetProperty(o => o.UpdatedByUserId, courierUserId));

        if (rowsAffected == 0)
        {
            throw new InvalidOperationException($"Failed to update order {orderId} status to {newOrderStatus}");
        }

        // 3. Create order status history record
        var orderStatusHistory = new OrderStatusHistory
        {
            OrderId = orderId,
            Status = newOrderStatus,
            CreatedAt = completionTime,
            CreatedByUserId = courierUserId
        };

        await _dataContext.Get<OrderStatusHistory>().AddAsync(orderStatusHistory);
        await _dataContext.SaveChangesAsync();

        // 4. Handle financial entry if it's a delivery
        if (shipmentType == ShipmentType.Delivery)
        {
            // Update financial entry status to Confirmed
            int financialRowsAffected = await _dataContext.Get<FinancialEntry>()
                .Where(fe => fe.OrderId == orderId)
                .Where(fe => fe.Status == FinancialEntryStatus.Pending)
                .Where(fe => fe.DeletedAt == null)
                .ExecuteUpdateAsync(
                    setter => setter
                        .SetProperty(fe => fe.Status, FinancialEntryStatus.Confirmed)
                        .SetProperty(fe => fe.UpdatedAt, completionTime)
                        .SetProperty(fe => fe.UpdatedByUserId, courierUserId));

            log.AppendLine($"Updated {financialRowsAffected} financial entries for order {orderId}");
        }

        log.AppendLine($"{shipmentTypeStr} for order {orderId} completed successfully, order status updated to {newOrderStatus}");
    }

    private async Task CompleteDeliveryWindowAsync(
        long deliveryWindowId, 
        long courierUserId, 
        DateTimeOffset completionTime,
        StringBuilder log)
    {
        log.AppendLine($"Completing delivery window {deliveryWindowId} at {completionTime.ToLocalTime():yyyy-MM-dd HH:mm:ss}");

        // Verify all shipments are completed
        bool allShipmentsCompleted = await _dataContext.Get<Shipment>()
            .Where(s => s.DeliveryWindowId == deliveryWindowId)
            .Where(s => s.DeletedAt == null)
            .AllAsync(s => s.Status == ShipmentStatus.Completed);

        if (!allShipmentsCompleted)
        {
            throw new InvalidOperationException("Cannot complete delivery window - not all shipments are completed");
        }

        int rowsAffected = await _dataContext.Get<DeliveryWindow>()
            .Where(dw => dw.DeliveryWindowId == deliveryWindowId)
            .Where(dw => dw.Status == DeliveryWindowStatus.InProgress)
            .Where(dw => dw.DeletedAt == null)
            .ExecuteUpdateAsync(
                setter => setter
                    .SetProperty(dw => dw.Status, DeliveryWindowStatus.Completed)
                    .SetProperty(dw => dw.UpdatedAt, completionTime)
                    .SetProperty(dw => dw.UpdatedByUserId, courierUserId));

        if (rowsAffected == 0)
        {
            throw new InvalidOperationException($"Failed to complete delivery window {deliveryWindowId}");
        }

        log.AppendLine($"Delivery window {deliveryWindowId} completed successfully");
    }

    // Helper methods for realistic simulation timing
    private int GetRandomTravelTime() => Random.Shared.Next(8, 25); // 8-25 minutes to travel between locations
    private int GetRandomPickupTime() => Random.Shared.Next(5, 15); // 5-15 minutes for pickup
    private int GetRandomDeliveryTime() => Random.Shared.Next(3, 10); // 3-10 minutes for delivery
}

public class SimulationResultDTO
{
    public long DeliveryWindowId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public double TotalDurationHours { get; set; }
    public int ProcessedShipments { get; set; }
    public string SimulationLog { get; set; } = string.Empty;
}
#endif