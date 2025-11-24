using OnTrack.Application.Entities.Address;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Shipments;

public class GetOrderShipmentDTO
{
    public long? DeliveryWindowId { get; set; }
    public required ShipmentType Type { get; set; }
    public required ShipmentStatus Status { get; set; }
    public AddressDTO? Address { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public string? Comments { get; set; }
}