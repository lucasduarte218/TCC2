using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.RouteCalculation;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Orders;

public class GetOrderResultDTO
{
    public required long OrderId { get; set; }
    public required string Description { get; set; }
    public required OrderStatus Status { get; set; }
    public required OrderType Type { get; set; }
    public GetCompanyResultDTO? Company { get; set; }
    public string? CustomerName { get; set; }
    public List<GetOrderHistoryResultDTO>? StatusHistory { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public RouteInfoDetailsDTO? RouteInfoDetails { get; set; }
    public GetOrderShipmentDTO? Pickup { get; set; }
    public GetOrderShipmentDTO? Delivery { get; set; }
    public GetOrderPaymentResultDTO? Payment { get; set; }
    public string? Comments { get; set; }
}