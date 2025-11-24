using OnTrack.API.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.Orders.Responses;

public class GetOrderStatusHistoryResponse
{
    public OrderStatus Status { get; set; }
    public DateTimeOffset Date { get; set; }
    public GetUserResponse User { get; set; }
}