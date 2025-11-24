namespace OnTrack.Application.Entities.Shipments;

public class GetAvailableAssignmentsDTO
{
    public List<AvailableDeliveryWindowDTO> DeliveryWindows { get; set; } = [];
    public List<AvailableShipmentAssignmentsDTO> Shipments { get; set; } = [];
}