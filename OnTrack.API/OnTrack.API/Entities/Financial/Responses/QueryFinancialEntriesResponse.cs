using OnTrack.API.Entities.Companies.Responses;
using OnTrack.API.Entities.Orders.Responses;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Financial.Responses;

public class QueryFinancialEntriesResponse
{
    public long FinancialEntryId { get; set; }
    public long CompanyId { get; set; }
    public long? OrderId { get; set; }
    public long? ContractId { get; set; }
    public long? InvoiceId { get; set; }
    public long? OriginInvoiceId { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public EntryType Type { get; set; }
    public EntrySubType SubType { get; set; }
    public FinancialEntryStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public GetCompanyResponse? Company { get; set; }
    public GetOrderResponse? Order { get; set; }
}