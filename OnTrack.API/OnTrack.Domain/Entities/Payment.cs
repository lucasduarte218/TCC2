using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;

namespace OnTrack.Domain.Entities;

public class Payment : AuditableEntityBase
{
    public long PaymentId { get; set; }
    public long OrderId { get; set; }
    public Order Order { get; set; }
    public decimal Amount { get; set; }
    public int Installments { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public long? CollectedByUserId { get; set; }
    public User? CollectedBy { get; set; }
    public DateTimeOffset? CollectedAt { get; set; }
    public string? Comments { get; set; }
}