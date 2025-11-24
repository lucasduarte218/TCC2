using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Financial.Responses;

public class CreateManualFinancialEntryResponse
{
    public long FinancialEntryId { get; set; }
    public long CompanyId { get; set; }
    public long ContractId { get; set; }
    public EntrySubType SubType { get; set; }
    public EntryType Type { get; set; }
    public decimal Amount { get; set; }
    public FinancialEntryStatus Status { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? ReferenceKey { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}