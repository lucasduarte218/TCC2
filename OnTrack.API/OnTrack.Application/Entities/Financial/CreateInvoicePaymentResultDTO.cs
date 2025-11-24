using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Financial;

public class CreateInvoicePaymentResultDTO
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
    
    // Informações do processamento
    public required decimal InvoiceTotalAmount { get; set; }
    public required decimal RemainingAmount { get; set; }
    public bool IsFullPayment { get; set; }
    public bool IsOverpayment { get; set; }
    public decimal? OverpaymentAmount { get; set; }
    public decimal? AdditionalFeeApplied { get; set; }
    
    // Entradas financeiras geradas
    public List<QueryFinancialEntriesResultDTO> GeneratedEntries { get; set; } = [];
    public int TotalEntriesGenerated { get; set; }
}