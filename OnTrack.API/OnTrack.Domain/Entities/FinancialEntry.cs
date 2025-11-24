using OnTrack.Domain.Common;
using OnTrack.Domain.Enums;

namespace OnTrack.Domain.Entities;

public class FinancialEntry : AuditableEntityBase
{
    public long FinancialEntryId { get; set; }
    public string Description { get; set; } = string.Empty;
    public long CompanyId { get; set; }
    public long? OrderId { get; set; }
    public long? ContractId { get; set; }
    public decimal Amount { get; set; }
    public EntryType Type { get; set; }
    public EntrySubType SubType { get; set; }
    public FinancialEntryStatus Status { get; set; }
    public long? InvoiceId { get; set; }
    public long? OriginInvoiceId { get; set; }
    public string? Notes { get; set; }
}