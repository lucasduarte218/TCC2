using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Shipments.Requests;

public class AssignShipmentItemRequest
{
    public required long OrderId { get; set; }
    public required ShipmentType Type { get; set; }
}
