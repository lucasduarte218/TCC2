using OnTrack.Application.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Orders;

public class GetOrderHistoryResultDTO
{
    public required DateTimeOffset Date { get; set; }
    public required OrderStatus Status { get; set; }
    public required GetUserResultDTO User { get; set; }
}