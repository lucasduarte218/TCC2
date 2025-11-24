using OnTrack.API.Entities.Companies.Responses;

namespace OnTrack.API.Entities.Financial.Responses;

public class QueryCompanyBalanceResponse
{
    public long CompanyBalanceId { get; set; }
    public long CompanyId { get; set; }
    public decimal AccumulatedBalance { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public bool IsStale { get; set; }
    public GetCompanyResponse? Company { get; set; }
    public int TotalEntries { get; set; }
    public decimal TotalDebits { get; set; }
    public decimal TotalCredits { get; set; }
    public DateTimeOffset? LastTransactionDate { get; set; }
}