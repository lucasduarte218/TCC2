using OnTrack.API.Entities.Companies.Responses;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.API.Entities.Orders.Responses;

public class OrderDetailsResponse
{
    public required long OrderId { get; set; }
    public required string Description { get; set; }
    public string? CustomerName { get; set; }
    public string? Comments { get; set; }
    public OrderType Type { get; set; }
    public OrderStatus Status { get; set; }
    public GetOrderPaymentResponse? Payment { get; set; }
    public CompanyResponse? Company { get; set; }
    public RouteInfoDetails? RouteInfo { get; set; }
}