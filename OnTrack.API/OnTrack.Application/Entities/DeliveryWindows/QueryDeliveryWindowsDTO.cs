using OnTrack.Application.Entities.Queries;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.DeliveryWindows;

public class QueryDeliveryWindowsDTO : GetItemsQueryDTO
{
    public string? CourierUsername { get; set; }
    public List<DeliveryWindowStatus> Status { get; set; } = [];
    public long? DeliveryWindowId { get; set; }
}