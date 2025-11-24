using OnTrack.Application.Entities.Queries;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Financial;

public class QueryFinancialEntriesDTO : GetItemsQueryDTO
{
    public long? CompanyId { get; set; }
    public long? OrderId { get; set; }
    public long? ContractId { get; set; }
    public List<EntryType> Types { get; set; } = [];
    public List<EntrySubType> SubTypes { get; set; } = [];
    public List<FinancialEntryStatus> Statuses { get; set; } = [];
}