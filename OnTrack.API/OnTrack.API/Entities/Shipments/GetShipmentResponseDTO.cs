using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Shipments;

public class GetDeliveryWindowShipmentResponse
{    
    public required long OrderId { get; set; }
    public required ShipmentStatus Status { get; set; }
    public required ShipmentType Type { get; set; }
}