using OnTrack.API.Entities.Companies.Responses;
using OnTrack.API.Entities.Contracts;
using OnTrack.API.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Financial.Responses;

public class GetInvoiceDetailsResponse
{
    public long InvoiceId { get; set; }
    public long CompanyId { get; set; }
    public long ContractId { get; set; }
    public DateTimeOffset PeriodStart { get; set; }
    public DateTimeOffset PeriodEnd { get; set; }
    public decimal TotalAmount { get; set; }
    public InvoiceStatus Status { get; set; }
    public DateTimeOffset DueDate { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    // Informações do criador
    public GetUserResponse? CreatedBy { get; set; }

    // Informações relacionadas
    public GetCompanyResponse? Company { get; set; }
    public GetContractResponse? Contract { get; set; }

    public List<QueryFinancialEntriesResponse> Lines { get; set; } = [];

    public List<QueryFinancialEntriesResponse> RelatedEntries { get; set; } = [];

    // Pagamentos associados
    public List<GetInvoicePaymentResponse> Payments { get; set; } = [];

    // Informações de status
    public bool IsOverdue { get; set; }
    public int DaysUntilDue { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal RemainingAmount { get; set; }
    public bool IsFullyPaid { get; set; }
}