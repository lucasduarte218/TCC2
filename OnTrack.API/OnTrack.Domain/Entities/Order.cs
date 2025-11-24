using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.Domain.Entities;

public class Order : AuditableEntityBase
{
    public long OrderId { get; set; }
    public string Description { get; set; }
    public long? CompanyId { get; set; }
    public long? DeliveryWindowId { get; set; }
    public Payment Payment { get; set; }
    public Company Company { get; set; }
    public string? CustomerName { get; set; }
    public string? Comments { get; set; }
    public OrderType Type { get; set; }
    public OrderStatus Status { get; set; }
    public RouteInfoDetails? RouteInfo { get; set; }
    public List<Shipment> Shipments { get; set; } = [];
}