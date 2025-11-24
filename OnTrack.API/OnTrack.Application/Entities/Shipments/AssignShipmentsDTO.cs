namespace OnTrack.Application.Entities.Shipments;

public class AssignShipmentsDTO
{
    public long? DeliveryWindowId { get; set; }
    public List<AssignShipmentItemDTO> Shipments { get; set; } = [];
}