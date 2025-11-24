using OnTrack.Application.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Shipments.Responses;

public class DeliveryWindowAssignmentsResponse
{
    public long DeliveryWindowId { get; set; }
    public string Description { get; set; } = string.Empty;
    public DeliveryWindowStatus Status { get; set; }
    public GetUserResultDTO? Courier { get; set; }
}