using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;

namespace OnTrack.Domain.Entities;

public class InvoicePayment : AuditableEntityBase
{
    public long InvoicePaymentId { get; set; }
    public long InvoiceId { get; set; }
    public Invoice Invoice { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTimeOffset? PaymentDate { get; set; }
    public DateTimeOffset? ConfirmedAt { get; set; }
    public long? ConfirmedByUserId { get; set; }
    public User? ConfirmedBy { get; set; }
    public string TransactionReference { get; set; }
    public string Comments { get; set; }
}