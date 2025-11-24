using OnTrack.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnTrack.Application.Entities.Financial;

public class CreateInvoicePaymentDTO
{
    public required long InvoiceId { get; set; }
    public required decimal Amount { get; set; }
    public required PaymentMethod Method { get; set; }
    public string? TransactionReference { get; set; }
    public string? Comments { get; set; }
    public DateTimeOffset? PaymentDate { get; set; }
    
    // Taxas adicionais aplicadas apenas se o pagamento for menor que o valor da fatura
    public decimal? AdditionalFee { get; set; }
    public string? AdditionalFeeDescription { get; set; }
}