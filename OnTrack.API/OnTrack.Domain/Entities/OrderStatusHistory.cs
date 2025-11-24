using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;

namespace OnTrack.Domain.Entities;

public class OrderStatusHistory : AuditableEntityBase
{
    public long OrderStatusHistoryId { get; set; }
    public OrderStatus Status { get; set; }
    public long OrderId { get; set; }
    public Order Order { get; set; }
    public User CreatedBy { get; set; }
}