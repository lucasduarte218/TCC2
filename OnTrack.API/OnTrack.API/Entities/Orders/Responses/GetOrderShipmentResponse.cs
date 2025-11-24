using OnTrack.Application.Entities.Address;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Orders.Responses;

public class GetOrderShipmentResponse
{
    public required ShipmentType Type { get; set; }
    public required ShipmentStatus Status { get; set; }
    public long? DeliveryWindowId { get; set; }
    public AddressDTO? Address { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public string? Comments { get; set; }
}