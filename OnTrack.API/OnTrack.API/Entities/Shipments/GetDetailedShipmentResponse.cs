using OnTrack.API.Entities.Orders.Responses;
using OnTrack.Application.Entities.Address;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Shipments;

public class GetDetailedShipmentResponse
{
    public long ShipmentId { get; set; }
    public long OrderId { get; set; }
    public string OrderDescription { get; set; }
    public ShipmentStatus Status { get; set; }
    public ShipmentType Type { get; set; }
    public AddressDTO? Address { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public string? Comments { get; set; }
    public OrderDetailsResponse? Order { get; set; }
}