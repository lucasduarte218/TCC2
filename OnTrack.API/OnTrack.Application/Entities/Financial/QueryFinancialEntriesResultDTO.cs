using OnTrack.Application.Entities.Companies;
using OnTrack.Application.Entities.Orders;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Financial;

public class QueryFinancialEntriesResultDTO
{
    public required long FinancialEntryId { get; set; }
    public required long CompanyId { get; set; }
    public long? OrderId { get; set; }
    public long? ContractId { get; set; }
    public long? InvoiceId { get; set; }
    public long? OriginInvoiceId { get; set; }
    public string Description { get; set; }
    public required decimal Amount { get; set; }
    public required EntryType Type { get; set; }
    public required EntrySubType SubType { get; set; }
    public required FinancialEntryStatus Status { get; set; }
    public string? Notes { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public GetCompanyResultDTO? Company { get; set; }
    public GetOrderResultDTO? Order { get; set; }
}