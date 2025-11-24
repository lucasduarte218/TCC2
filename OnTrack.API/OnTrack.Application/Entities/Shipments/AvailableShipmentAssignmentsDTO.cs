using OnTrack.Application.Entities.Address;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Shipments;

public class AvailableShipmentAssignmentsDTO
{
    public long OrderId { get; set; }
    public string OrderDescription { get; set; } = string.Empty;
    public ShipmentStatus Status { get; set; }
    public ShipmentType Type { get; set; }
    public long? DeliveryWindowId { get; set; }
    public AddressDTO Address { get; set; }
}
