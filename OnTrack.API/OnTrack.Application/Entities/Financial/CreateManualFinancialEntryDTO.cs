using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Financial;

public class CreateManualFinancialEntryDTO
{
    public required long CompanyId { get; set; }
    public required long ContractId { get; set; }
    public required EntrySubType SubType { get; set; }
    public required EntryType Type { get; set; }
    public required decimal Amount { get; set; }
    public required string Description { get; set; }
    public string? Notes { get; set; }
    public string? TransactionReference { get; set; }
}