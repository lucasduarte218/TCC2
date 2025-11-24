using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Shipments;

public class GetDeliveryWindowShipmentResultDTO
{
    public required long ShipmentId { get; set; }
    public required long OrderId { get; set; }
    public required ShipmentStatus Status { get; set; }
    public required ShipmentType Type { get; set; }
}