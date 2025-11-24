namespace OnTrack.API.Entities.DeliveryWindows.Requests;

public class QueryDeliveryWindowsRequest : ApiCollectionRequest
{
    public string? CourierUsername { get; set; }
    public string? Status { get; set; }
}