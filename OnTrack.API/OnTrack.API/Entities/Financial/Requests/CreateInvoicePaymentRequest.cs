using OnTrack.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Financial.Requests;

public class CreateInvoicePaymentRequest
{
    [Required]
    public long InvoiceId { get; set; }

    [Required]
    [Range(0.0, double.MaxValue, ErrorMessage = "O valor do pagamento não pode ser negativo")]
    public decimal Amount { get; set; }

    [Required]
    public PaymentMethod Method { get; set; }

    public string? TransactionReference { get; set; }
    public string? Comments { get; set; }
    public DateTimeOffset? PaymentDate { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "A taxa adicional não pode ser negativa")]
    public decimal? AdditionalFee { get; set; }
    
    public string? AdditionalFeeDescription { get; set; }
}