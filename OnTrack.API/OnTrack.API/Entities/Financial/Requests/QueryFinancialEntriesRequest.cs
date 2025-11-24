namespace OnTrack.API.Entities.Financial.Requests;

public class QueryFinancialEntriesRequest : ApiCollectionRequest
{
    public long? CompanyId { get; set; }
    public long? OrderId { get; set; }
    public long? ContractId { get; set; }
    public string? Type { get; set; }
    public string? SubType { get; set; }
    public string? Status { get; set; }
}