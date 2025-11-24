using OnTrack.API.Entities.Companies.Responses;
using OnTrack.API.Entities.Routes;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Orders.Responses;

public class GetOrderResponse
{
    public required long OrderId { get; set; }
    public required string Description { get; set; }
    public OrderStatus Status { get; set; }
    public OrderType Type { get; set; }
    public string? CustomerName { get; set; }
    public GetCompanyResponse? Company { get; set; }
    public DateTimeOffset CreatedAt { get; set; }    
    public List<GetOrderStatusHistoryResponse>? StatusHistory { get; set; }
    public RouteInfoDetailsResponse? Route { get; set; }
    public GetOrderShipmentResponse? Pickup { get; set; }
    public GetOrderShipmentResponse? Delivery { get; set; }
    public GetOrderPaymentResponse? Payment { get; set; }
    public string? Comments { get; set; }
}