namespace OnTrack.API.Entities.Shipments.Requests;

public class AssignShipmentsRequest
{
    public long? DeliveryWindowId { get; set; }
    public required List<AssignShipmentItemRequest> Shipments { get; set; }
}