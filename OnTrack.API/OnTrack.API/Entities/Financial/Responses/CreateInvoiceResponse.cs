using OnTrack.API.Entities.Companies.Responses;
using OnTrack.API.Entities.Contracts;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Financial.Responses;

public class CreateInvoiceResponse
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
    public GetCompanyResponse? Company { get; set; }
    public GetContractResponse? Contract { get; set; }
    public List<QueryFinancialEntriesResponse> Entries { get; set; } = [];
    public int TotalEntriesCount { get; set; }
}