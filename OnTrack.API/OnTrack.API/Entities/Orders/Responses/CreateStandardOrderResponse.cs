using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Orders.Responses;

public class CreateStandardOrderResponse
{
    public required long OrderId { get; set; }
    public required string Description { get; set; }
    public required OrderStatus Status { get; set; }
    public required OrderType Type { get; set; }
    public required long CompanyId { get; set; }
    public required string CustomerName { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string? Comments { get; set; }
}