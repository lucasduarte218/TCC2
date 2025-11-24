using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Domain.Entities;

public class Shipment : AuditableEntityBase
{
    public long ShipmentId { get; set; }
    public long OrderId { get; set; }
    public Order? Order { get; set; }
    public ShipmentType Type { get; set; }
    public ShipmentStatus Status { get; set; }
    public Address Address { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public long? DeliveryWindowId { get; set; }
    public DeliveryWindow? DeliveryWindow { get; set; }
    public string? Comments { get; set; }
}