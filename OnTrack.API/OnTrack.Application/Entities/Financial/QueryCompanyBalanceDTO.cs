using OnTrack.Application.Entities.Queries;

namespace OnTrack.Application.Entities.Financial;

public class QueryCompanyBalanceDTO : GetItemsQueryDTO
{
    public long? CompanyId { get; set; }
    public decimal? MinBalance { get; set; }
    public decimal? MaxBalance { get; set; }
    public bool IncludeZeroBalance { get; set; } = true;
}