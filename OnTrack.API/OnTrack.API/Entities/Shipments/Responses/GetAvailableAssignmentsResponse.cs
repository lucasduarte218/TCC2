namespace OnTrack.API.Entities.Shipments.Responses;

public class GetAvailableAssignmentsResponse
{
    public List<DeliveryWindowAssignmentsResponse> DeliveryWindows { get; set; } = [];
    public List<ShipmentAssignmentResponse> Shipments { get; set; } = [];
}