using OnTrack.API.Entities.Financial.Responses;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Financial.Responses;

public class CreateInvoicePaymentResponse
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
    
    // Informações do processamento
    public decimal InvoiceTotalAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public bool IsFullPayment { get; set; }
    public bool IsOverpayment { get; set; }
    public decimal? OverpaymentAmount { get; set; }
    public decimal? AdditionalFeeApplied { get; set; }
    
    // Entradas financeiras geradas
    public List<QueryFinancialEntriesResponse> GeneratedEntries { get; set; } = [];
    public int TotalEntriesGenerated { get; set; }
}