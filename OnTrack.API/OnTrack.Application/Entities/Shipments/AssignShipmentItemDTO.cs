using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Shipments;

public class AssignShipmentItemDTO
{
    public long OrderId { get; set; }
    public ShipmentType Type { get; set; }
}
