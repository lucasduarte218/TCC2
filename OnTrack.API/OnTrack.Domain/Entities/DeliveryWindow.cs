using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;

namespace OnTrack.Domain.Entities;

public class DeliveryWindow : AuditableEntityBase
{
    public long DeliveryWindowId { get; set; }
    public required string Description { get; set; }
    public DeliveryWindowStatus Status { get; set; }
    public User Courier { get; set; }
    public long? CourierUserId { get; set; }
    public ICollection<Shipment> Shipments { get; set; }
}