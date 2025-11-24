using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Contracts;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Financial;

public class QueryInvoicesResultDTO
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
    public GetCompanyResultDTO? Company { get; set; }
    public GetContractResultDTO? Contract { get; set; }
    public bool IsOverdue { get; set; }
    public int DaysUntilDue { get; set; }
}