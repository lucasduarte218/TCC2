using OnTrack.Application.Entities.Address;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Shipments;

public class GetDetailedShipmentResultDTO
{
    public required long ShipmentId { get; set; }
    public required long OrderId { get; set; }
    public required string OrderDescription { get; set; }
    public required ShipmentStatus Status { get; set; }
    public required ShipmentType Type { get; set; }
    public AddressDTO? Address { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public string? Comments { get; set; }
}