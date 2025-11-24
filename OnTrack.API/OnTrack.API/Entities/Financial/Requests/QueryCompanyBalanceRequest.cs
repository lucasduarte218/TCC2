namespace OnTrack.API.Entities.Financial.Requests;

public class QueryCompanyBalanceRequest : ApiCollectionRequest
{
    public long? CompanyId { get; set; }
    public decimal? MinBalance { get; set; }
    public decimal? MaxBalance { get; set; }
    public bool IncludeZeroBalance { get; set; } = true;
}