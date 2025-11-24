using OnTrack.API.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Financial.Responses;

public class GetInvoicePaymentResponse
{
    public long InvoicePaymentId { get; set; }
    public long InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTimeOffset? PaymentDate { get; set; }
    public DateTimeOffset? ConfirmedAt { get; set; }
    public string? TransactionReference { get; set; }
    public string? Comments { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    
    // Informações do usuário que confirmou o pagamento (se houver)
    public GetUserResponse? ConfirmedBy { get; set; }
}