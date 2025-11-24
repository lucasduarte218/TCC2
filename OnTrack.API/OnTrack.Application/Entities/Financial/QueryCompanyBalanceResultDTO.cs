using OnTrack.Application.Entities.Companies;

namespace OnTrack.Application.Entities.Financial;

public class QueryCompanyBalanceResultDTO
{
    public required long CompanyBalanceId { get; set; }
    public required long CompanyId { get; set; }
    public required decimal AccumulatedBalance { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public bool IsStale { get; set; }
    public GetCompanyResultDTO? Company { get; set; }
    public int TotalEntries { get; set; }
    public decimal TotalDebits { get; set; }
    public decimal TotalCredits { get; set; }
    public DateTimeOffset? LastTransactionDate { get; set; }
}