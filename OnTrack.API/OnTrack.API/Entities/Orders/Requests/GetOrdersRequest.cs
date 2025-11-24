namespace OnTrack.API.Entities.Orders.Requests;

public class GetOrdersRequest : ApiCollectionRequest
{
    public long? CompanyId { get; set; }
    public string? Status { get; set; }
    public string? Type { get; set; }
}