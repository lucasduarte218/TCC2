namespace OnTrack.API.Entities.DeliveryWindows.Requests;

public class GetActiveDeliveryWindowRequest
{
    /// <summary>
    /// Optional username of the courier. If not provided, will use the authenticated courier.
    /// Only Admin and Root users can specify this parameter.
    /// </summary>
    public string? CourierUsername { get; set; }
}