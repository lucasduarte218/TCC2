using OnTrack.Application.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Financial;

public class GetInvoicePaymentResultDTO
{
    public required long InvoicePaymentId { get; set; }
    public required long InvoiceId { get; set; }
    public required decimal Amount { get; set; }
    public required PaymentMethod Method { get; set; }
    public required PaymentStatus Status { get; set; }
    public DateTimeOffset? PaymentDate { get; set; }
    public DateTimeOffset? ConfirmedAt { get; set; }
    public string? TransactionReference { get; set; }
    public string? Comments { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    
    // Informações do usuário que confirmou o pagamento (se houver)
    public GetUserResultDTO? ConfirmedBy { get; set; }
}