using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Application.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Financial;

public class GetInvoiceDetailsResultDTO
{
    public required long InvoiceId { get; set; }
    public required long CompanyId { get; set; }
    public required long ContractId { get; set; }
    public required DateTimeOffset PeriodStart { get; set; }
    public required DateTimeOffset PeriodEnd { get; set; }
    public required decimal TotalAmount { get; set; }
    public required InvoiceStatus Status { get; set; }
    public required DateTimeOffset DueDate { get; set; }
    public string? Notes { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    // Informações do criador
    public GetUserResultDTO? CreatedBy { get; set; }

    // Informações relacionadas
    public GetCompanyResultDTO? Company { get; set; }
    public GetContractResultDTO? Contract { get; set; }

    // Entradas que compõem a fatura (InvoiceId)
    public List<QueryFinancialEntriesResultDTO> Lines { get; set; } = [];

    // Entradas que existem por causa da fatura (OriginInvoiceId)
    public List<QueryFinancialEntriesResultDTO> RelatedEntries { get; set; } = [];

    // Pagamentos associados
    public List<GetInvoicePaymentResultDTO> Payments { get; set; } = [];

    // Informações de status
    public bool IsOverdue => DueDate < DateTimeOffset.UtcNow && Status != InvoiceStatus.Paid && Status != InvoiceStatus.Cancelled;
    public int DaysUntilDue => (int)(DueDate - DateTimeOffset.UtcNow).TotalDays;
    public decimal TotalPaid => Payments.Sum(p => p.Amount);
    public decimal RemainingAmount => Math.Max(0, TotalAmount - TotalPaid);
    public bool IsFullyPaid => RemainingAmount <= 0;
}